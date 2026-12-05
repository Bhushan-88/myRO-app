variable "aws_region" {
  description = "AWS region for MyStayRo deployment"
  type        = string
  default     = "ap-south-1"
}

variable "project_name" {
  description = "Project prefix for resource naming"
  type        = string
  default     = "mystayro"
}

variable "environment" {
  description = "Deployment environment"
  type        = string
  default     = "pilot"
}

variable "enable_nat_gateway" {
  description = "Set false for Free-Tier (ECS uses public IP in public subnet); true for private-subnet prod"
  type        = bool
  default     = false
}

variable "ecs_desired_count" {
  description = "Number of ECS Fargate tasks (set 0 when idle to pause Fargate charges)"
  type        = number
  default     = 1
}

variable "sql_server_version" {
  description = "Orderable sqlserver-ex engine version supporting db.t3.micro"
  type        = string
}

variable "github_repo" {
  description = "GitHub repository in owner/repo format for OIDC trust"
  type        = string
  default     = "Bhushan-88/myRO-app"
}

variable "custom_domain" {
  description = "Optional custom domain (e.g. app.example.com). Leave empty for free *.cloudfront.net HTTPS"
  type        = string
  default     = ""
}

variable "acm_certificate_arn" {
  description = "Optional ACM certificate ARN (must be in us-east-1 for CloudFront)"
  type        = string
  default     = ""
}
