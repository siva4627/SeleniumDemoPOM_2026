pipeline {
    agent {
        label 'docker-vm'
    }

    environment {
        COMPOSE_FILE = "${env.BRANCH_NAME == 'main' ? 'compose.yaml' : 'compose.smoketests.yaml'}"
    }

    stages {
        stage('Checkout') {
            steps {
                cleanWs()
                checkout scm
            }
        }

        stage('Run Smoke & API Tests (Non-Main / PRs)') {
            when {
                not { branch 'main' }
            }
            steps {
                sh '''
                    mkdir -p allure-results
                    docker compose -f compose.smoketests.yaml up --build --abort-on-container-exit --exit-code-from tests
                '''
            }
        }

        stage('Run Full Regression Suite (Main Branch)') {
            when {
                branch 'main'
            }
            steps {
                sh '''
                    mkdir -p allure-results
                    docker compose -f compose.yaml up --build --abort-on-container-exit --exit-code-from tests
                '''
            }
        }
    }

    post {
        always {
            sh "docker compose -f ${env.COMPOSE_FILE} down -v || true"
            allure commandline: 'allure',
                   includeProperties: false,
                   results: [[path: 'allure-results']]
        }
		failure {
            emailext(
                to: 'sivatesting4627@gmail.com',
                subject: "[FAILED] ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
                mimeType: 'text/html',
                body: "<p>Build failed on branch <b>${env.BRANCH_NAME}</b>. Check the <a href='${env.BUILD_URL}allure'>Allure Report</a>.</p>"
            )
        }
        fixed {
            emailext(
                to: 'sivatesting4627@gmail.com',
                subject: "[FIXED] ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
                mimeType: 'text/html',
                body: "<p>Build is back to green on branch <b>${env.BRANCH_NAME}</b>! View the <a href='${env.BUILD_URL}allure'>Allure Report</a>.</p>"
            )
        }
    }
}
