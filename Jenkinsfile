pipeline {
    agent any

    stages {
        stage('Debug PR Variables') {
        steps {
            script {
                echo "CHANGE_ID=${env.CHANGE_ID}"
                echo "CHANGE_BRANCH=${env.CHANGE_BRANCH}"
                echo "CHANGE_TARGET=${env.CHANGE_TARGET}"
            }
        }
    }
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
                catchError(buildResult: 'FAILURE', stageResult: 'FAILURE') {
                    bat 'dotnet test --settings RunSettings/chrome.runsettings'
                }
                bat 'if exist allure-results robocopy allure-results allure-results-chrome /E /MOVE & if %ERRORLEVEL% LSS 8 exit /b 0'
            }
        }
        stage('Run Firefox Tests') {
		    steps {
                catchError(buildResult: 'FAILURE', stageResult: 'FAILURE') {
			        bat 'dotnet test --settings RunSettings/firefox.runsettings'
                }
                bat 'if exist allure-results robocopy allure-results allure-results-firefox /E /MOVE & if %ERRORLEVEL% LSS 8 exit /b 0'
		    }
	    }
        stage('Run Edge Tests') {
		    steps {
                catchError(buildResult: 'FAILURE', stageResult: 'FAILURE') {
			        bat 'dotnet test --settings RunSettings/edge.runsettings'clear
                    }
                bat 'if exist allure-results robocopy allure-results allure-results-edge /E /MOVE & if %ERRORLEVEL% LSS 8 exit /b 0'
		    }
	    }
    }

    post {
        always {
            allure(results: [
            [path: 'allure-results-chrome'],
            [path: 'allure-results-firefox'],
            [path: 'allure-results-edge']
            ])

            archiveArtifacts artifacts: 'allure-results-*/**', allowEmptyArchive: true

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