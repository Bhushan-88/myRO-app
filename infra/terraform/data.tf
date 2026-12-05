# 1. Auto-generate strong DB password & JWT secret (stored only in tfstate + SSM)
resource "random_password" "db" {
  length  = 24
  special = false
}

resource "random_password" "jwt_key" {
  length  = 48
  special = false
}

# 2. RDS DB Subnet Group (2 Private Subnets)
resource "aws_db_subnet_group" "main" {
  name       = "${var.project_name}-db-subnets"
  subnet_ids = aws_subnet.private[*].id

  tags = {
    Name = "${var.project_name}-db-subnets"
  }
}

# 3. Free-Tier RDS SQL Server Express
resource "aws_db_instance" "sqlserver" {
  identifier              = "${var.project_name}-sqlserver"
  engine                  = "sqlserver-ex"
  engine_version          = var.sql_server_version
  instance_class          = "db.t3.micro"
  allocated_storage       = 20
  storage_type            = "gp2"
  storage_encrypted       = true
  multi_az                = false
  publicly_accessible     = false
  username                = "mystayroadmin"
  password                = random_password.db.result
  db_subnet_group_name    = aws_db_subnet_group.main.name
  vpc_security_group_ids  = [aws_security_group.rds.id]
  backup_retention_period = 1
  skip_final_snapshot     = true
  deletion_protection     = false

  tags = {
    Name = "${var.project_name}-sqlserver"
  }
}

# 4. Amazon EFS (Persistent storage for /app/App_Data/document-uploads)
resource "aws_efs_file_system" "uploads" {
  creation_token   = "${var.project_name}-uploads"
  encrypted        = true
  performance_mode = "generalPurpose"
  throughput_mode  = "bursting"

  tags = {
    Name = "${var.project_name}-uploads"
  }
}

resource "aws_efs_mount_target" "uploads" {
  count           = 2
  file_system_id  = aws_efs_file_system.uploads.id
  subnet_id       = aws_subnet.private[count.index].id
  security_groups = [aws_security_group.efs.id]
}

resource "aws_efs_access_point" "uploads" {
  file_system_id = aws_efs_file_system.uploads.id

  posix_user {
    gid = 0
    uid = 0
  }

  root_directory {
    path = "/document-uploads"
    creation_info {
      owner_gid   = 0
      owner_uid   = 0
      permissions = "0755"
    }
  }
}

# 5. SSM Parameter Store (Always Free SecureString)
resource "aws_ssm_parameter" "db_connection" {
  name        = "/${var.project_name}/${var.environment}/db-connection"
  description = "RDS SQL Server connection string for MyStayRo API"
  type        = "SecureString"
  value       = "Server=${aws_db_instance.sqlserver.address},1433;Database=MyStayRo;User Id=${aws_db_instance.sqlserver.username};Password=${random_password.db.result};TrustServerCertificate=True"
}

resource "aws_ssm_parameter" "jwt_key" {
  name        = "/${var.project_name}/${var.environment}/jwt-key"
  description = "JWT signing key for MyStayRo API"
  type        = "SecureString"
  value       = random_password.jwt_key.result
}
