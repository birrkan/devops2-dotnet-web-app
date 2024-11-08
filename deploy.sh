#!/bin/bash
set -e

echo "Deploying to ECS"

if [ -z "$ECS_TASK_FAMILY" ]; then
  echo "ECS_TASK_FAMILY is not set"
  exit 1
fi

# Retrieve the current task definition
NEW_TASK_DEF=$(aws ecs describe-task-definition --task-definition $ECS_TASK_FAMILY)

# Update the task definition
UPDATED_TASK_DEF=$(echo $NEW_TASK_DEF | jq \
  --arg IMAGE "$ECR_REPO_URL:$IMAGE_TAG" \
  --arg ROLE_ARN "$EXECUTION_ROLE_ARN" \
  '.taskDefinition |
   .containerDefinitions[0].image=$IMAGE |
   .executionRoleArn=$ROLE_ARN |
   del(.status, .revision, .taskDefinitionArn, .requiresAttributes, .compatibilities, .registeredAt, .registeredBy)')

# Save the updated task definition to a file
echo "$UPDATED_TASK_DEF" > updated-task-def.json

# Register the new task definition
aws ecs register-task-definition --cli-input-json file://updated-task-def.json

# Update the ECS service to use the new task definition
aws ecs update-service --cluster $ECS_CLUSTER_NAME --service $ECS_SERVICE_NAME --force-new-deployment
