Documentation for Renji-Backend Structure

The design is based on SOLID Principle. Primarily on SRP, OCP and DIP

* User Authentication
[AuthController - API Controller] Handles the HTTP Request/Response for user authentication.
[Authentication - Service] Handles the core logic for user authentication. 

* Database Operation / Transactions
[SQLServerAuthenticationRepository - Repository] Handles sql server database communication for User Authentication.
[SQLServerCachingRepository - Repository] Handles sql server database communication for Caching.
[Transaction - Service] Handles Database Transaction/s.


All of the Interfaces here are from IAuthentication

* Caching
[Caching] depends on SQLServerCachingRepository
