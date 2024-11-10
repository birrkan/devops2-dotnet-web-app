# Application repo:

A .NET web application that runs on AWS ECS using Fargate with RDS integration where in one of the pages of the app, the user can leave notes on the page that is visible to everyone.

Provisioned the infrastructure using Terraform as Infrastructure as Code (IaC) and automated application deployment through GitLab CI/CD pipelines.

# application in action:
![alt text](screenshots/webapp.gif)

# infrastructure pipeline where terraform sets up and destroys the infrastructure on AWS:
![](screenshots/infra-pipeline.png)
(Taking down the infrastruce is a manual action)

# application pipeline:
![alt text](screenshots/app-pipeline.png)

# security groups relationship:
![alt text](screenshots/sg.png)
Future security group improvements:  
- Add port 443 for secure connection
- Instead of all outbound egress from ECS security group, add VPC endpoint to ECR for a secure isolation

# infrastructure diagram:
![alt text](screenshots/infra.png)

# VPC diagram:
![alt text](screenshots/vpc.png)

# seperate dev and prod state files on s3:
![alt text](screenshots/seperate-states.png)
![alt text](screenshots/state-files.png)

# during infra setup pipeline parameters are stored in the parameter store and in the later stage application pipeline retrieves these parameters:
![alt text](screenshots/parameter-store.png)

# database secrets are stored in the secrets manager:
![alt text](screenshots/database-secrets.png)
