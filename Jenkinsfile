pipeline {
    agent any

    stages {

        stage('Checkout') {
            steps {
                cleanWs() // Deletes stale files in the workspace
                git branch: 'main',
                    credentialsId: 'github-pat01',
                    url: 'https://github.com/siva4627/SeleniumDemoPOM_2026.git'
            }
        }

        stage('Restore') {
            steps {
                bat 'dotnet clean'
                bat 'dotnet restore'
            }
        }

        stage('Build') {
            steps {
                bat 'dotnet build'
            }
        }

        stage('Run Tests') {
            steps {
                bat 'dotnet test'
            }
        }
    }
    post {
        success {
        emailext(
            subject: "SUCCESS: ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
            body: """
            Build completed successfully.

            Job: ${env.JOB_NAME}
            Build: ${env.BUILD_NUMBER}

            Build URL:
            ${env.BUILD_URL}
            """,
            to: "sivatesting4627@gmail.com",
            from: "sivatesting4627@gmail.com"
        )
    }
    failure {
        emailext(
            subject: "FAILED: ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
            body: """
            Build failed.

            Job: ${env.JOB_NAME}
            Build: ${env.BUILD_NUMBER}

            Build URL:
            ${env.BUILD_URL}
            """,
            to: "sivatesting4627@gmail.com",
            from: "sivatesting4627@gmail.com"
        )
    }

        always {
            allure(
                results: [[path: 'allure-results']]
            )
        }
    }
}