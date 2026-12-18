Feature: Restful Booker CRUD Operations
  Я хочу протестувати всі CRUD операції та контроль доступу для бронювань
  Щоб переконатися в коректній роботі Web API

Scenario: Get all booking IDs
	When I request all booking IDs
	Then the response status code should be 200
	And the list of booking IDs should not be empty

Scenario: Create a new booking
	When I create a new booking with firstname "Pavlo" and lastname "Koval" and price 150
	Then the response status code should be 200
	And the created booking should have firstname "Pavlo" and price 150

Scenario: Read an existing booking by ID
	Given a booking exists for "Ivan" "Petrenko" with price 200
	When I get the booking by its ID
	Then the response status code should be 200
	And the retrieved booking should have firstname "Ivan" and price 200

Scenario: Update an existing booking (PUT)
	Given a booking exists for "Olena" "Shevchenko" with price 120
	When I update the booking to "Olena" "Updated" with price 350
	Then the response status code should be 200
	And the retrieved booking should have firstname "Olena" and price 350

Scenario: Partially update a booking (PATCH)
	Given a booking exists for "Taras" "Melnyk" with price 180
	When I partially update the booking firstname to "Maksym"
	Then the response status code should be 200
	And the retrieved booking should have firstname "Maksym" and price 180

Scenario: Delete a booking and verify removal
	Given a booking exists for "Petro" "Bondar" with price 90
	When I delete the booking
	Then the response status code should be 201
	When I get the booking by its ID
	Then the response status code should be 404

Scenario: Update booking without authorization is forbidden
	Given a booking exists for "Andriy" "Boyko" with price 100
	When I try to update the booking without a token
	Then the response status code should be 403
