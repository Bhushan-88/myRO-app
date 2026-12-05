# MyStayRo AWS Infrastructure (Terraform)

This directory contains the **Terraform Infrastructure as Code (IaC)** definitions that provision and connect all AWS resources for the **MyStayRo** platform (`Angular 19 SPA` + `.NET 10 Web API` + `SQL Server` + `EFS Document Storage`).

> Looking for the CI/CD pipeline and application deployment guide? See [deploy.md](./deploy.md).

---

## 1. How the Infrastructure Works (Architecture & Component Flow)

Terraform provisions the infrastructure in **5 interconnected layers** using an automatic dependency graph:

```text
Layer 1: Foundation & Inputs (providers.tf, variables.tf)
   │
   ▼
Layer 2: Network & Security Boundaries (vpc.tf)
   ├── VPC (10.0.0.0/16) + 2 Public Subnets + 2 Private Subnets across 2 AZs
   ├── Internet Gateway (Public) + Conditional NAT Gateway (enable_nat_gateway)
   └── Security Group Chain: ALB SG (80/443) ──► ECS SG (8080) ──► RDS SG (1433) & EFS SG (2049)
   │
   ▼
Layer 3: Stateful Data & Secrets (data.tf)
   ├── Random Passwords (DB + JWT Key) ──► SSM Parameter Store (/mystayro/pilot/*)
   ├── RDS SQL Server Express (db.t3.micro, Private Subnets)
   └── Amazon EFS + 2 Private Mount Targets + Access Point (/document-uploads)
   │
   ▼
Layer 4: Container Compute & Load Balancing (compute.tf)
   ├── Amazon ECR (API Docker Registry + 5-image lifecycle cleanup)
   ├── CloudWatch Log Group (/ecs/mystayro-api, 7-day retention)
   ├── IAM ECS Execution Role (ECR pull + CloudWatch logs + SSM parameter read)
   ├── Application Load Balancer (Public Subnets) ──► Target Group (:8080, /api/health)
   └── ECS Fargate Cluster + Task Definition (EFS mounted + SSM injected) + Service
   │
   ▼
Layer 5: Edge CDN & CI/CD Identity (frontend.tf, github_oidc.tf)
   ├── Private S3 Bucket (OAC-locked) + CloudFront (/* → S3, /api/* → ALB)
   └── GitHub OIDC Identity Provider + Least-Privilege IAM Deploy Role
```

### How Traffic & Dependencies Connect
1. **Network Isolation (`vpc.tf`):**
   - Resources are spread across **2 Availability Zones** (required by ALB and RDS DB Subnet Groups).
   - **Security Group Chaining:** Instead of opening ports to `0.0.0.0/0`, each tier trusts only the Security Group ID of the tier directly above it (`ALB → ECS → RDS / EFS`).
   - **Free-Tier NAT Toggle (`enable_nat_gateway`):** When `false` (default), no NAT Gateway is created (saving ~$32/month), and ECS tasks launch in public subnets with `assign_public_ip = true` so they can pull images from ECR and fetch SSM parameters while remaining protected by `mystayro-ecs-sg` (port `8080` open only to the ALB). Setting `enable_nat_gateway = true` moves ECS tasks into private subnets behind a NAT Gateway.
2. **Database, Storage & Secrets (`data.tf`):**
   - `random_password` generates alphanumeric credentials (`special = false` so ADO.NET connection strings never break on `;` or `=`), which Terraform combines with the RDS endpoint and stores as encrypted `SecureString` values in **SSM Parameter Store**.
   - **RDS SQL Server** (`sqlserver-ex` on `db.t3.micro`, `20 GB gp2`) runs inside private subnets with no public IP. The `MyStayRo` database itself is created automatically on first API startup by EF Core (`DbSeeder.SeedAsync()`).
   - **Amazon EFS** creates mount targets in both private subnets and exposes `/document-uploads` through an EFS Access Point (`Uid=0/Gid=0`, `0755`), giving the `.NET 10` container persistent storage at `/app/App_Data/document-uploads`.
3. **Compute & Health Checks (`compute.tf`):**
   - **ECS Fargate** runs the API container (`256` CPU / `512` MB RAM). At startup, the **ECS Execution Role** reads `ConnectionStrings__Default` and `Jwt__Key` from SSM Parameter Store and injects them as environment variables into the container.
   - The **ALB** probes `HTTP /api/health` on port `8080`. A `120`-second `health_check_grace_period_seconds` prevents the ALB from terminating the container while initial EF Core migrations and seeding complete.
4. **CDN & Reverse Proxy (`frontend.tf`):**
   - **S3** is completely private (`block_public_acls`, `restrict_public_buckets`). Only **CloudFront** can read objects via **Origin Access Control (OAC)** (`AWS:SourceArn` bucket policy condition).
   - CloudFront routes `/api/*` to the ALB with `Managed-CachingDisabled` and `Managed-AllViewer` (preserving `Authorization` JWT headers and POST bodies), while serving Angular static files from S3 on `/*`.
   - Mapping HTTP `403` → `/index.html` (`200`) supports Angular client-side routes without overriding real JSON `404` responses from the API.
5. **Passwordless CI/CD Trust (`github_oidc.tf`):**
   - Registers `token.actions.githubusercontent.com` as an **IAM OIDC Provider** and creates `mystayro-github-actions-role` scoped to `Bhushan-88/myRO-app` (supporting both standard `repo:owner/repo:*` and GitHub's immutable ID `sub` format).

---

## 2. File-by-File Breakdown

| File | Purpose | Key Resources |
|---|---|---|
| [`providers.tf`](./providers.tf) | Terraform version, AWS & Random providers, global `default_tags` | `terraform`, `provider "aws"` |
| [`variables.tf`](./variables.tf) | Input parameters for region, NAT toggle, Fargate scale, SQL version, domain | `aws_region`, `enable_nat_gateway`, `ecs_desired_count`, `sql_server_version`, `github_repo`, `custom_domain`, `acm_certificate_arn` |
| [`vpc.tf`](./vpc.tf) | 2-AZ VPC, subnets, IGW, conditional NAT, route tables, and 4 Security Groups | `aws_vpc.main`, `aws_subnet.public/private`, `aws_nat_gateway.main`, `aws_security_group.alb/ecs/rds/efs` |
| [`data.tf`](./data.tf) | Passwords, RDS SQL Server, EFS filesystem/mount targets/access point, SSM secrets | `random_password.*`, `aws_db_instance.sqlserver`, `aws_efs_*`, `aws_ssm_parameter.*` |
| [`compute.tf`](./compute.tf) | Container registry, logs, IAM execution role, ALB, ECS cluster/task/service | `aws_ecr_repository.api`, `aws_cloudwatch_log_group.api`, `aws_lb.api`, `aws_ecs_service.api` |
| [`frontend.tf`](./frontend.tf) | Private S3 bucket, OAC, CloudFront distribution (`/*` & `/api/*`), bucket policy | `aws_s3_bucket.frontend`, `aws_cloudfront_origin_access_control.frontend`, `aws_cloudfront_distribution.main` |
| [`github_oidc.tf`](./github_oidc.tf) | GitHub Actions OIDC trust and least-privilege deployment permissions | `aws_iam_openid_connect_provider.github`, `aws_iam_role.github_actions`, `aws_iam_role_policy.github_deploy` |
| [`outputs.tf`](./outputs.tf) | Exposes generated endpoints, bucket/distribution IDs, and IAM Role ARN | `ecr_repository_url`, `alb_dns_name`, `rds_endpoint`, `cloudfront_url`, `github_actions_role_arn` |

---

## 3. Step-by-Step Terraform Execution Guide

Run all commands inside `infra/terraform/` (Linux/Ubuntu Bash):

```bash
cd infra/terraform
```
- **Explanation:** Sets the working directory to the Terraform root module.

### Step 1 — Configure `terraform.tfvars`
```bash
MY_REGION=$(aws configure get region)
SQL_VER=$(aws rds describe-orderable-db-instance-options --engine sqlserver-ex --db-instance-class db.t3.micro --region "${MY_REGION:-us-east-1}" --query "OrderableDBInstanceOptions[0].EngineVersion" --output text)
cat <<EOF > terraform.tfvars
aws_region         = "${MY_REGION:-us-east-1}"
sql_server_version = "${SQL_VER}"
EOF
```
- **Explanation:** Detects your AWS CLI region and queries a Free-Tier-compatible `sqlserver-ex` version for `db.t3.micro`, writing them into gitignored `terraform.tfvars`.

### Step 2 — Initialize, Format, and Validate
```bash
terraform init
```
- **Explanation:** Downloads the AWS (`~> 5.0`) and Random (`~> 3.6`) providers and initializes `.terraform/`.

```bash
terraform fmt -check
```
- **Explanation:** Verifies all `.tf` files follow standard Terraform HCL formatting.

```bash
terraform validate
```
- **Explanation:** Checks syntax, variable types, and resource attribute references without calling AWS APIs.

### Step 3 — Bootstrap ECR First (Targeted Apply)
```bash
terraform apply -target=aws_ecr_repository.api -target=aws_ecr_lifecycle_policy.api -auto-approve
```
- **Explanation:** Creates only the ECR repository and lifecycle policy first so the initial API Docker image can be pushed before the ECS service starts pulling `:latest`.

```bash
ECR_URL=$(terraform output -raw ecr_repository_url)
REGION=$(echo "$ECR_URL" | cut -d'.' -f4)
aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "${ECR_URL%/*}"
docker build --platform linux/amd64 -t "${ECR_URL}:latest" ../../backend/MyStayRo.Api
docker push "${ECR_URL}:latest"
```
- **Explanation:** Logs Docker into ECR, builds the `.NET 10` image for Fargate (`linux/amd64`), and pushes `:latest` so ECS startup succeeds immediately.

### Step 4 — Plan and Apply the Remaining Infrastructure
```bash
terraform plan -out=tfplan
```
- **Explanation:** Computes the execution diff against AWS state and saves the exact change set to `tfplan` for review.

```bash
terraform apply tfplan
```
- **Explanation:** Creates all remaining resources (VPC, RDS SQL Server, EFS, SSM, ALB, ECS, S3, CloudFront, IAM OIDC) in dependency order (~10–15 minutes).

```bash
terraform output
```
- **Explanation:** Displays all resource outputs (`cloudfront_url`, `alb_dns_name`, `rds_endpoint`, `s3_bucket_name`, `cloudfront_distribution_id`, `github_actions_role_arn`).

---

## 4. Infrastructure Verification Commands

```bash
terraform state list
```
- **Explanation:** Lists every AWS resource currently tracked in `terraform.tfstate`.

```bash
aws ecs wait services-stable --cluster mystayro-cluster --services mystayro-api-service
```
- **Explanation:** Blocks until ECS confirms at least one Fargate task is `RUNNING` and passing ALB health checks.

```bash
curl -i "http://$(terraform output -raw alb_dns_name)/api/health"
```
- **Explanation:** Directly tests the ALB-to-ECS `/api/health` path (`200 OK` confirms ECS, SSM secrets, and SQL Server connectivity).

```bash
curl -i "$(terraform output -raw cloudfront_url)/api/health"
```
- **Explanation:** Tests end-to-end HTTPS traffic through CloudFront's `/api/*` behavior to the ALB and ECS backend.

---

## 5. Scaling, Pausing Costs, and Teardown

```bash
terraform apply -var="ecs_desired_count=0" -auto-approve
```
- **Explanation:** Sets ECS Fargate task count to `0` when idle to stop Fargate compute billing while preserving RDS, S3, and CloudFront.

```bash
terraform apply -var="enable_nat_gateway=true"
```
- **Explanation:** Switches ECS tasks into private subnets behind a NAT Gateway for strict production network isolation.

```bash
terraform destroy -auto-approve
```
- **Explanation:** Deletes all Terraform-managed resources in reverse dependency order (`force_delete`/`force_destroy` and `skip_final_snapshot = true` ensure clean removal).





curl -i -X POST "${CF_URL}/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@mystayro.com","password":"Demo@123"}'