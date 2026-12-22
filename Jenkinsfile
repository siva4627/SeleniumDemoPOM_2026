pipeline {
    agent {
        label 'docker-vm'
    }

    stages {
        stage('Checkout') {
            steps {
                cleanWs()
                checkout scm
            }
        }

        stage('Run the entire suite against all browsers') {
            steps {
                sh '''
                    mkdir -p allure-results
                    docker compose up --build --abort-on-container-exit --exit-code-from tests
                '''
            }
        }
    }

    post {
        always {
            sh 'docker compose down -v || true'
            allure commandline: 'allure',
                   includeProperties: false,
                   results: [[path: 'allure-results']]
        }
    }
}
