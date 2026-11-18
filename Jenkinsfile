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
        always {
            allure(
                results: [[path: 'allure-results']]
            )
        }
    }
}