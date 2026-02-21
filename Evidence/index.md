# Evidence

## Setup
- 00-setup01-evidence-folders.png
- 00-setup02-api-running-url.png
- 00-setup03-postman-environment.png
- 00-setup04-postman-collection-structure.png

## Security (API Key)
- 01-security/01-no-apikey-401.png
- 01-security/02-wrong-apikey-401.png
- 01-security/03-correct-apikey-200.png

## Users
- 02-users/01-post-users-201.png
- 02-users/02-post-users-invalid-email-400.png
- 02-users/03-post-users-duplicate-email-400.png
- 02-users/04-get-users-200.png
- 02-users/05-get-users-filter-active-200.png
- 02-users/06-get-user-by-id-200.png
- 02-users/07-get-user-notfound-404.png
- 02-users/08-put-user-200.png
- 02-users/09-delete-user-204.png
- 02-users/10-get-deleted-user-404.png

## Addresses
- 03-addresses/00-create-user-for-addresses-201.png
- 03-addresses/01-post-address-201.png
- 03-addresses/02-post-address-user-notfound-404.png
- 03-addresses/03-get-addresses-200.png
- 03-addresses/04-put-address-200.png
- 03-addresses/05-delete-address-204.png

## Currencies
- 04-currencies/01-post-eur-201.png
- 04-currencies/02-post-usd-201.png
- 04-currencies/03-post-currency-invalid-rate-400.png
- 04-currencies/04-post-currency-duplicate-code-400.png
- 04-currencies/05-get-currencies-200.png

## Conversion
- 05-conversion/01-convert-usd-to-pyg-200.png
- 05-conversion/02-convert-invalid-amount-400.png
- 05-conversion/03-convert-currency-notfound-404.png


Todos los endpoints fueron testeados con Postman.
Database: SQLite
Architecture: Clean Architecture
Validation: FluentValidation
Security: API Key middleware