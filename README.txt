Documentation for Renji-Backend Structure

The design is based on SOLID Principle. Primarily on SRP, OCP and DIP

* User Authentication
[AuthController - API Controller] Handles the HTTP Request/Response for user authentication.
[Authentication - Service] Handles the core logic for user authentication. 


* Database Operation / Transactions
[SQLServerAuthenticationRepository - Repository] Handles sql server database communication for User Authentication.
[SQLServerCachingRepository - Repository] Handles sql server database communication for Caching (Action and Incident Reports Controller).
[Transaction - Service] Handles Database Transaction/s.



* Caching
[Caching] depends on SQLServerCachingRepository
