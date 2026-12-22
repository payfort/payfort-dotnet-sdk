# Amazon Payment Services .NET SDK
<a href="https://paymentservices.amazon.com/" target="_blank">Amazon Payment Services</a> SDK offers seamless payments for Microsoft.NET platform merchants.  If you don't have an APS account click [here](https://paymentservices.amazon.com/) to sign up for Amazon Payment Services account.


## Getting Started
We know that payment processing is critical to your business. With this plugin we aim to increase your payment processing capabilities. Do you have a business-critical questions? View our quick reference [documentation](https://paymentservices.amazon.com/docs/EN/index.html) for key insights covering payment acceptance, integration, and reporting.


## Payment Options

* Integration Types
   * Redirection
   * Merchant Page
   * Hosted Merchant Page
   * Apple Pay
   * Installments
   * Recurring
   * MOTO
   * Trusted

* Maintenance Operations
   * Signature Calculation and Validation
   * Refund
   * Capture
   * Void
   * Check Status
   * Feedback Notification handling
   

## Changelog

| Plugin Version | Release Notes |
| :---: | :--- |
| 2.1.2 |   * Apple Pay merchant session URL is restricted to Apple domains (SSRF hardening) |
| 2.1.1 |   * 3DS Html XSS hardening |
| 2.1.0 |   * Signature Calculation is now in a seperate project <br/> * Serilog logger dependency is removed <br/> * Airlines additional request parameters are added <br/> * Merchant configuration file accepts multiple subaccounts <br/> MerchantConfiguration can be selected in runtime| 
| 2.0.0 |   * Integrated checkout experience options: Redirection, Merchant Page, Hosted Merchant Page, Apple Pay, Installments, Recurring, MOTO, Trusted <br/> * Partial/Full Refund, Single/Multiple Capture and Void events <br/> * Signature calculation and validation <br/> * Check Status as a function <br/> Feedback notification handling| 

## Running the sample application
`APSTestApplication/WebApp/MerchantSdkConfiguration.json` is a template and must never contain real credentials.
Provide them in one of these ways (checked in this order):

1. `APS_MERCHANT_CONFIG_PATH` environment variable pointing to a config file (for example one mounted from a secrets manager).
2. `APSTestApplication/WebApp/MerchantSdkConfiguration.local.json` — copy the template and fill in your values. `*.local.json` is git-ignored.

The committed `MerchantSdkConfiguration.json` is a placeholder template only; the sample app refuses to start if neither of the above is provided.

The template contains only the main account. The SDK validates every account and `ApplePay` block it finds, so add optional sections to your local copy only when you have real values for them:

- **Apple Pay:** add an `ApplePay` block inside every account (including sub-accounts) and set `APPLEPAY_CERT_PATH` and `APPLEPAY_CERT_PASSWORD`. Both are required; Apple Pay stays disabled otherwise, and the sample app refuses to start if the certificate is set but an account has no `ApplePay` block.
  ```json
  "ApplePay": {
    "AccessCode": "", "MerchantIdentifier": "", "RequestShaPhrase": "", "ResponseShaPhrase": "", "ShaType": "Sha256",
    "DisplayName": "Name to be displayed on Payment Sheet",
    "MerchantUid": "merchant.com.yourmerchant.identifier from Apple Developer portal",
    "DomainName": "fqdn verified on Apple Developer portal"
  }
  ```
- **Sub-accounts:** add a top-level `"SubAccounts": [ { "AccountType": "Subaccount1", ... } ]` array with the same fields as `SdkConfiguration`.

Never commit runtime logs (`logs/` is git-ignored). In its log output the SDK masks access codes, signatures, card tokens, authorization codes, card number, security code, expiry date and card holder name, card BIN, and customer email, name, phone number, IP address and billing/shipping street, street2 and postcode. For the customer, shipping-recipient and gift-recipient details sent with fraud-screening fields it also masks names, phone numbers, emails, date of birth, address lines, apartment numbers and zip codes. City, state and country stay in clear.

## API Documentation
This plugin has been implemented by using following [API library](https://paymentservices-reference.payfort.com/docs/api/build/index.html)

## Further Questions
Have any questions? Just get in [touch](https://paymentservices.amazon.com/get-in-touch)

## License
Released under the [MIT License](/LICENSE).
