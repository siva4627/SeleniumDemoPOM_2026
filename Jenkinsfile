pipeline {
    agent {
        label 'docker-vm'
    }

    triggers {
        cron(env.BRANCH_NAME == 'main' ? 'TZ=Asia/Kolkata\n0 12 * * *' : '')
    }

    environment {
        COMPOSE_FILE = "${env.BRANCH_NAME == 'main' ? 'compose.yaml' : 'compose.smokesuite.yaml'}"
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
                    docker compose -f compose.smokesuite.yaml up --build --abort-on-container-exit --exit-code-from tests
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

                script {
                def commitMsg = sh(script: 'git log -1 --pretty=%B', returnStdout: true).trim()
                def matchedKeys = (commitMsg =~ /SCRUM-\d+/).collect { it }.unique()
                if (!matchedKeys) {
                    matchedKeys = ['SCRUM-7']
                }
                jiraSendBuildInfo(
                    site: 'sivaeshwar1992.atlassian.net',
                    issueKeys: matchedKeys
                )
            }
        }
        failure {
            emailext(
                to: 'sivatesting4627@gmail.com',
                subject: "[FAILED] ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
                body: """==================== JENKINS BUILD NOTIFICATION ====================

						Status: ${currentBuild.currentResult}
						Branch / PR: ${env.BRANCH_NAME}
						Suite: ${env.COMPOSE_FILE}
						Build URL: ${env.BUILD_URL}
						Allure Report: ${env.BUILD_URL}allure
					"""
            )
        }
        fixed {
            emailext(
                to: 'sivatesting4627@gmail.com',
                subject: "[FIXED] ${env.JOB_NAME} - Build #${env.BUILD_NUMBER}",
                body: """==================== JENKINS BUILD NOTIFICATION ====================

						Status: ${currentBuild.currentResult}
						Branch / PR: ${env.BRANCH_NAME}
						Suite: ${env.COMPOSE_FILE}
						Build URL: ${env.BUILD_URL}
						Allure Report: ${env.BUILD_URL}allure
					"""
            )
        }
    }
}
