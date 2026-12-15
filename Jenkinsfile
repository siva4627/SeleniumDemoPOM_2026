pipeline {
    agent {
        label 'built-in'
    }
	
    parameters {
        choice(
            name: 'Browser',
            choices: ['all', 'firefox', 'chrome', 'edge'],
            description: 'Choosing the browsers from the choices'
        )
    }
	
    stages {
        stage('Checkout') {
            steps {
                cleanWs()
                checkout scm
            }
        }
		
        stage('Clean, Restore and Build the Solution') {
            steps {
                bat 'dotnet clean'
                bat 'dotnet restore'
				bat 'dotnet build'
            }
        }
        stage('Running the tests in selected browser') {
            matrix {
                axes {
                    axis {
                        name 'BROWSER'
                        values 'firefox', 'chrome', 'edge'
                    }
                }
                stages {
                    stage('Executing the tests') {
                        when {
                            anyOf {
                                allOf {
                                    expression { env.BRANCH_NAME == 'main' }
                                    expression { params.Browser == 'all' }
                                }
                                allOf {
                                    expression { env.BRANCH_NAME == 'main' }
                                    expression { params.Browser == BROWSER }
                                }
                                allOf {
                                    expression { env.BRANCH_NAME != 'main' }
                                    expression { BROWSER == 'chrome' }
                                }
                            }
                        }
                        steps {
                            echo "Selecting the browser ${BROWSER}"
                            script {
                                 def resultsDir = "${env.WORKSPACE}\\allure-results-${BROWSER}".replace('\\', '\\\\')
                            writeFile file: "allureConfig-${BROWSER}.json", text: """{"allure":{"directory":"${resultsDir}"}}"""
                            }
                            bat """
                              set ALLURE_CONFIG=%WORKSPACE%\\allureConfig-${BROWSER}.json
                              dotnet test --settings RunSettings/${BROWSER}.runsettings --filter Name=VerifyLogin
                            """
                        }
                    }
                }
            }
        }
    }

    post {
        always {
            allure(results: [
            [path: 'allure-results-firefox'],
            [path: 'allure-results-chrome'],
            [path: 'allure-results-edge']
        ])
        }
    }
}