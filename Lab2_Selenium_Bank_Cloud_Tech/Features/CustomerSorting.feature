Feature: Customer Sorting
  Як менеджер банку 
  Я хочу мати можливість сортувати клієнтів за іменем
  Щоб швидко знаходити потрібні дані

Scenario: Sort Customers by First Name
  Given I navigate to the XYZ Bank homepage
  When I click on the Bank Manager Login button
  And I click on the Customers button
  And I click on the First Name column header
  Then the customer list should be sorted by First Name
