Feature: Frankfurter Currency Exchange API
  Як користувач
  Я хочу отримувати актуальні курси валют через публічний API
  Щоб перевірити коректність конвертації та обробку невалідних валют

Scenario: Get latest exchange rate from EUR to USD
	Given the Frankfurter Currency API is available
	When I request the latest exchange rate from "EUR" to "USD"
	Then the currency response status code should be 200
	And the response should contain base currency "EUR" and a positive rate for "USD"

Scenario: Request exchange rate for an invalid currency returns 404
	Given the Frankfurter Currency API is available
	When I request the latest exchange rate from "INVALID" to "USD"
	Then the currency response status code should be 404