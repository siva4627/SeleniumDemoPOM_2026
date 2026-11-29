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

        stage('Run Chrome Tests') {
            steps {
                bat 'dotnet test --settings RunSettings/chrome.runsettings'
            }
        }
        stage('Run Firefox Tests') {
		    steps {
			    bat 'dotnet test --settings RunSettings/firefox.runsettings'
		    }
	    }
        stage('Run Tests') {
		    steps {
			    bat 'dotnet test --settings RunSettings/edge.runsettings'
		    }
	    }
    }

    post {
        always {
            allure(results: [[path: 'allure-results']])

            mail(
                to: 'sivatesting4627@gmail.com',
                subject: "${currentBuild.currentResult}: ${env.JOB_NAME} ${env.BUILD_NUMBER}",
                body: """
===================================
JENKINS BUILD NOTIFICATION
===================================

Build Status  : ${currentBuild.currentResult}
Job Name      : ${env.JOB_NAME}
Build Number  : ${env.BUILD_NUMBER}

Build URL:
${env.BUILD_URL}

Allure Report:
${env.BUILD_URL}allure

Triggered By:
${currentBuild.getBuildCauses()[0].shortDescription}

===================================
Regards,
Jenkins CI/CD Pipeline
===================================
"""
            )
        }
    }
}