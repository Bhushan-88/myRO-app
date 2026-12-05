# MyStayRo — End-to-End AWS & GitHub Actions Deployment Guide

This guide explains the **MyStayRo** application architecture, why each tool and AWS service is used, and the complete step-by-step instructions (with one-line command explanations) to provision the infrastructure and deploy the application via **Terraform** and **GitHub Actions (OIDC)**.

> For a deep dive into the Terraform modules and resource internals, see [`infra/terraform/README.md`](./infra/terraform/README.md).

---

## 1. Project & Cloud Architecture

MyStayRo is a two-tier managed residential leasing platform:
- **Frontend (`frontend/mystayro-web`):** Angular 19 SPA serving 5 role portals (`Admin`, `Owner`, `Tenant`, `VTP`, `Society`).
- **Backend (`backend/MyStayRo.Api`):** `.NET 10` Web API using Entity Framework Core + SQL Server and local disk document storage (`/app/App_Data/document-uploads`).

```text
[User Browser]
      │ HTTPS (443) — CloudFront SSL (or ACM Custom Domain)
      ▼
[Amazon CloudFront (CDN + Reverse Proxy)]
      │
      ├─── /* (Angular SPA routes) ───────────────► [Amazon S3 Bucket (Private via OAC)]
      │                                              (dist/mystayro-web/browser)
      └─── /api/* (API calls, uncached) ──────────► [Application Load Balancer (ALB)]
                                                     (Public Subnets, Health: /api/health)
                                                               │ HTTP (8080)
                                                               ▼
                                                    [Amazon ECS on Fargate]
                                                     (.NET 10 Web API Container)
                                                      │         │            │
                              ┌───────────────────────┘         │            └─────────────────────┐
                              ▼ (TCP 1433)                      ▼ (NFS 2049)                       ▼
                   [Amazon RDS (SQL Server)]          [Amazon EFS Volume]              [AWS SSM Parameter Store]
                      (Private Subnets)          (/app/App_Data/document-uploads)       (DB ConnStr, Jwt__Key)
                                                                │
                                                                ▼
                                                    [Amazon CloudWatch Logs]
                                                      (/ecs/mystayro-api)

--- CI/CD Automation ---
[GitHub Push (main)] ──► [GitHub Actions] ──(IAM OIDC Role, No Static Keys)──► [ECR + ECS + S3 + CloudFront]
```

### Why This Architecture Works
1. **Zero CORS Issues & End-to-End HTTPS:** CloudFront serves the Angular UI from S3 on `/*` and proxies `/api/*` to the ALB. Because both live on the same HTTPS origin (`https://<id>.cloudfront.net`), the Angular production build calls `/api` directly without CORS errors.
2. **SPA Routing Compatibility:** Private S3 + CloudFront OAC returns HTTP `403` on client-side Angular routes (e.g., `/admin`, `/login`); mapping `403 → /index.html (200)` keeps Angular routing working without masking real JSON `404` responses from `/api/*`.
3. **Stateless Container + Persistent Storage:** `.NET 10` containers stay replaceable while uploaded documents persist on **Amazon EFS** and relational data lives in **Amazon RDS**.
4. **Passwordless CI/CD:** GitHub Actions authenticates to AWS via **IAM OIDC** short-lived tokens—no static `AWS_ACCESS_KEY_ID` or `AWS_SECRET_ACCESS_KEY` is stored in GitHub.
5. **Free-Tier Cost Optimization:** Uses `enable_nat_gateway = false` (avoids ~$32/mo NAT charges), **SSM Parameter Store** (free vs Secrets Manager), `db.t3.micro` `sqlserver-ex` with `gp2`, 7-day CloudWatch log retention, and a 5-image ECR lifecycle policy.

---

## 2. Tools & AWS Services Used

### Tools
| Tool | Why It Is Used |
|---|---|
| **Terraform (`>= 1.6.0`)** | Provisions and tears down the entire AWS environment reproducibly as code (`infra/terraform/`). |
| **Docker** | Builds the multi-stage `.NET 10` container image (`backend/MyStayRo.Api/Dockerfile`) for `linux/amd64`. |
| **AWS CLI v2** | Authenticates Docker to ECR, queries RDS versions, inspects ECS/CloudWatch logs, and verifies endpoints. |
| **.NET 10 SDK** | Restores, builds, and runs `MyStayRo.Api.Tests` before deployment. |
| **Node.js 20 & Angular CLI 19** | Installs dependencies (`npm ci`) and compiles the production SPA bundle (`dist/mystayro-web/browser`). |
| **Git & GitHub Actions** | Runs PR checks (`.github/workflows/ci.yml`) and automated AWS deployments (`.github/workflows/deploy.yml`). |

### AWS Services
| AWS Service | Why It Is Used |
|---|---|
| **Amazon VPC & Security Groups** | Isolates network across 2 AZs using chained Security Groups (`ALB → ECS → RDS / EFS`). |
| **Amazon RDS (`sqlserver-ex`)** | Managed SQL Server database in private subnets; `DbSeeder` runs EF Core migrations automatically at API boot. |
| **Amazon EFS** | Persistent NFS storage mounted at `/app/App_Data/document-uploads` for `LocalDocumentStorageService`. |
| **AWS SSM Parameter Store** | Free `SecureString` storage for `ConnectionStrings__Default` and `Jwt__Key` injected into ECS at runtime. |
| **Amazon ECR** | Private Docker registry (`mystayro-api`) with vulnerability scanning (`scan_on_push`) and 5-image cleanup. |
| **Amazon ECS (Fargate) + ALB** | Runs serverless `.NET 10` containers on port `8080` behind an ALB health-checking `/api/health`. |
| **Amazon CloudWatch Logs** | Collects container logs in `/ecs/mystayro-api` with 7-day retention. |
| **Amazon S3 + CloudFront (+ optional ACM)** | Hosts Angular static files privately via OAC and delivers HTTPS globally with `/api/*` reverse proxying. |
| **AWS IAM (OIDC Provider)** | Allows GitHub Actions (`Bhushan-88/myRO-app`) to assume `mystayro-github-actions-role` securely. |

---

## 3. Prerequisites & Repository Readiness

Ensure these tools and codebase settings are ready before deploying:
- **Installed CLI Tools:** `git`, `aws` (configured with `aws configure`), `docker` (daemon running), `terraform`, `dotnet` (10.x), and `node` (20.x).
- **Angular Production Config:** `frontend/mystayro-web/angular.json` replaces `environment.ts` (`http://localhost:5091/api`) with `environment.production.ts` (`/api`) during `--configuration=production`.
- **Backend `.dockerignore`:** `backend/MyStayRo.Api/.dockerignore` prevents local `bin/`, `obj/`, `App_Data/`, and dev settings from entering the Docker build context.
- **Root `.gitignore`:** Blocks `*.tfstate*`, `.terraform/`, `*.tfvars`, `tfplan`, and `*.csv`/`*.pem`/`*.key` from being committed to Git.

---

## 4. Step-by-Step Deployment Instructions

*(Commands below target an Ubuntu/Linux terminal with AWS CLI, Docker, Terraform, and Git.)*

### Step 1 — Verify Local Tools & AWS Identity
```bash
aws sts get-caller-identity
```
- **Explanation:** Confirms your AWS CLI credentials are valid and prints your target AWS Account ID.

```bash
docker info --format "{{.ServerVersion}}" && terraform --version
```
- **Explanation:** Verifies the Docker daemon is running and Terraform (`>= 1.6.0`) is installed.

---

### Step 2 — Configure Terraform Variables (`terraform.tfvars`)
```bash
cd infra/terraform
```
- **Explanation:** Moves into the Terraform infrastructure directory.

```bash
MY_REGION=$(aws configure get region)
SQL_VER=$(aws rds describe-orderable-db-instance-options --engine sqlserver-ex --db-instance-class db.t3.micro --region "${MY_REGION:-us-east-1}" --query "OrderableDBInstanceOptions[0].EngineVersion" --output text)
```
- **Explanation:** Reads your default AWS region and fetches a Free-Tier-compatible SQL Server Express engine version for `db.t3.micro`.

```bash
cat <<EOF > terraform.tfvars
aws_region         = "${MY_REGION:-us-east-1}"
sql_server_version = "${SQL_VER}"
EOF
```
- **Explanation:** Saves your region and SQL Server version into gitignored `terraform.tfvars` (ensure `sql_server_version` is a single version string such as `"16.00.4245.2.v1"`).

---

### Step 3 — Initialize & Validate Terraform
```bash
terraform init
```
- **Explanation:** Downloads the AWS and Random Terraform providers and initializes the local working directory.

```bash
terraform fmt -check && terraform validate
```
- **Explanation:** Checks HCL formatting and validates resource configuration syntax before provisioning.

---

### Step 4 — Bootstrap ECR & Push Initial `.NET 10` API Image
*(Pushing `:latest` before creating the ECS service ensures Fargate starts cleanly without image-pull errors.)*

```bash
terraform apply -target=aws_ecr_repository.api -target=aws_ecr_lifecycle_policy.api -auto-approve
```
- **Explanation:** Creates only the ECR repository and lifecycle policy first so the initial Docker image can be uploaded.

```bash
ECR_URL=$(terraform output -raw ecr_repository_url)
REGION=$(echo "$ECR_URL" | cut -d'.' -f4)
aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "${ECR_URL%/*}"
```
- **Explanation:** Retrieves the ECR registry URL/region and authenticates Docker to push images to AWS ECR.

```bash
docker build --platform linux/amd64 -t "${ECR_URL}:latest" ../../backend/MyStayRo.Api
```
- **Explanation:** Builds the multi-stage `.NET 10` API image targeting `linux/amd64` (ECS Fargate architecture).

```bash
docker push "${ECR_URL}:latest"
```
- **Explanation:** Pushes the initial `:latest` container image to your private Amazon ECR repository.

---

### Step 5 — Provision the Full AWS Infrastructure
```bash
terraform plan -out=tfplan
```
- **Explanation:** Generates and saves an execution preview of all AWS resources to be created.

```bash
terraform apply tfplan
```
- **Explanation:** Creates the VPC, RDS SQL Server, EFS, SSM parameters, ALB, ECS service, S3, CloudFront, and IAM OIDC role (~10–15 minutes).

```bash
terraform output
```
- **Explanation:** Displays all generated values (`cloudfront_url`, `s3_bucket_name`, `cloudfront_distribution_id`, `github_actions_role_arn`, `alb_dns_name`, `rds_endpoint`).

---

### Step 6 — Configure GitHub Actions & Trigger Automated Deployment
In GitHub (**Repository → Settings → Secrets and variables → Actions**):
1. Create **Repository Secret**:
   - `AWS_ROLE_ARN` = full ARN from `terraform output -raw github_actions_role_arn` (e.g. `arn:aws:iam::<ACCOUNT_ID>:role/mystayro-github-actions-role`).
2. Create **Repository Variables**:
   - `AWS_REGION` = your AWS region (e.g. `us-east-1`).
   - `S3_BUCKET_NAME` = value from `terraform output -raw s3_bucket_name`.
   - `CF_DISTRIBUTION_ID` = value from `terraform output -raw cloudfront_distribution_id`.

Commit and push to `main` (use a GitHub Personal Access Token with both `repo` and `workflow` scopes when pushing workflow files):
```bash
cd ../..
git add .gitignore .github/workflows/deploy.yml infra/terraform/*.tf frontend/mystayro-web/angular.json backend/MyStayRo.Api/.dockerignore
```
- **Explanation:** Stages the `.gitignore`, CI/CD pipeline, Terraform files, Angular production config, and `.dockerignore`.

```bash
git commit -m "feat(devops): deploy MyStayRo on AWS with Terraform and GitHub Actions OIDC"
```
- **Explanation:** Creates a commit containing the infrastructure and deployment pipeline configuration.

```bash
git push origin main
```
- **Explanation:** Pushes to `main` and triggers `.github/workflows/deploy.yml` (`test-backend` → `deploy-backend` & `deploy-frontend`).

---

## 5. Verification & Accessing the Live Application

```bash
cd infra/terraform
aws ecs wait services-stable --cluster mystayro-cluster --services mystayro-api-service
```
- **Explanation:** Waits until the ECS Fargate service reports a stable, healthy running task.

```bash
CF_URL=$(terraform output -raw cloudfront_url)
curl -sI "$CF_URL" | head -n 5
```
- **Explanation:** Verifies the Angular frontend returns `HTTP/2 200` over CloudFront HTTPS.

```bash
curl -i "${CF_URL}/api/health"
```
- **Explanation:** Verifies end-to-end API connectivity through CloudFront `/api/*` → ALB → ECS → SQL Server (`HTTP/2 200` JSON).

```bash
aws logs tail /ecs/mystayro-api --since 10m
```
- **Explanation:** Streams the last 10 minutes of `.NET 10` API startup and migration logs from CloudWatch.

Open `CF_URL` (`https://<distribution>.cloudfront.net`) in your browser. Default seeded demo logins (password `Demo@123`):
- **Admin:** `admin@mystayro.com`
- **Owner:** `owner@demo.com`
- **Tenant:** `tenant@demo.com`
- **VTP:** `vtp@demo.com`
- **Society:** `society@demo.com`

---

## 6. Cost Control & Teardown

```bash
cd infra/terraform
terraform apply -var="ecs_desired_count=0" -auto-approve
```
- **Explanation:** Scales ECS Fargate tasks to `0` when idle to stop Fargate compute charges without deleting your database or CDN.

```bash
terraform destroy -auto-approve
```
- **Explanation:** Removes all Terraform-provisioned AWS resources cleanly in reverse dependency order to stop all billing.
