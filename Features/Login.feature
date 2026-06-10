Feature: Login

Scenario: Login with valid credentials

Given User launches Demoblaze application

When User clicks Login menu

And User enters username "Nknaveen096"

And User enters password "nknaveen@123"

And User clicks Login button

Then User should be logged in successfully