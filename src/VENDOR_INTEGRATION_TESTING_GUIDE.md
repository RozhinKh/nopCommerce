# Vendor-Specific Integration Testing Guide

## Overview

This document provides comprehensive guidance for testing vendor-specific integrations in the nopCommerce system, including PayPal, UPS, FedEx, ECB Exchange Rate, and Facebook external authentication.

## Table of Contents

1. [PayPal Direct Payment Integration](#paypal-direct-payment-integration)
2. [UPS Shipping Integration](#ups-shipping-integration)
3. [FedEx Shipping Integration](#fedex-shipping-integration)
4. [ECB Exchange Rate Integration](#ecb-exchange-rate-integration)
5. [Facebook External Authentication](#facebook-external-authentication)
6. [Configuration Management](#configuration-management)
7. [Error Handling Patterns](#error-handling-patterns)
8. [Testing Checklist](#testing-checklist)

---

## PayPal Direct Payment Integration

### Overview

The PayPal Direct payment plugin enables customers to pay using credit cards processed through PayPal's payment gateway. It supports both sandbox (testing) and live (production) environments.

### Configuration

**Settings Location**: Admin Panel → Configuration → Payment Methods → PayPal Direct

**Required Settings**:
- **Client ID**: PayPal API signature (obtained from PayPal Developer account)
- **Client Secret**: PayPal API secret key
- **Use Sandbox**: Toggle for sandbox/live environment
- **Transaction Mode**: Authorize only OR Authorize & Capture
- **Pass Purchased Items**: Include item details in payment request

### Test Scenarios

#### 1. Sandbox Connection Test
```csharp
[Test]
public void PayPal_SandboxConnection_Succeeds()
{
    // Verify sandbox credentials are properly configured
    var settings = new PayPalDirectPaymentSettings
    {
        UseSandbox = true,
        ClientId = "<sandbox-client-id>",
        ClientSecret = "<sandbox-secret>"
    };
    
    // Credentials should be valid format
    Assert.IsTrue(settings.ClientId.Length > 20);
    Assert.IsTrue(settings.ClientSecret.Length > 20);
}
```

#### 2. Payment Transaction Test
```
Test Case: Process a $50 test payment
1. Navigate to Checkout
2. Select PayPal Direct as payment method
3. Enter test credit card (PayPal provides test card numbers)
4. Complete payment process
5. Verify payment status changes to "Paid" in order details
Expected: Payment processes successfully, order status updates
```

#### 3. Error Handling Tests

| Error Scenario | Expected Behavior |
|---|---|
| Invalid Credentials | API returns 401 Unauthorized, user sees "Payment failed" message |
| Network Timeout | Request retries 2-3 times, then shows "Service unavailable" message |
| Card Declined | PayPal returns specific error, user sees "Card declined" message |
| Malformed Response | Application handles JSON parsing error, logs error, shows generic message |
| Rate Limited (429) | Wait and retry, or show "Too many requests" message |

### API Endpoints

**Sandbox**: `https://api.sandbox.paypal.com`
**Production**: `https://api.paypal.com`

### Response Parsing

PayPal returns JSON responses. Example successful response:
```json
{
  "id": "SALE-2024-001",
  "state": "approved",
  "transactions": [
    {
      "amount": {
        "total": "50.00",
        "currency": "USD"
      },
      "related_resources": [
        {
          "sale": {
            "id": "12345678",
            "state": "completed"
          }
        }
      ]
    }
  ]
}
```

### Success Criteria

- ✓ Settings load without errors
- ✓ API context initializes with valid credentials
- ✓ Payment processor initializes all dependencies
- ✓ Valid payment requests are processed
- ✓ Invalid/missing credentials are detected
- ✓ Network timeouts are handled gracefully
- ✓ API error responses are parsed correctly
- ✓ User receives appropriate error messages

---

## UPS Shipping Integration

### Overview

The UPS shipping plugin calculates shipping rates and provides tracking information using the UPS OnlineTools API.

### Configuration

**Settings Location**: Admin Panel → Configuration → Shipping Rates → UPS

**Required Settings**:
- **Access Key**: UPS API access license number
- **Username**: UPS API username
- **Password**: UPS API password
- **Use Sandbox**: Toggle for testing/production
- **Packing Type**: By Dimensions, By Weight, or One Item Per Package
- **Packaging Type**: Package type code for shipments

### Test Scenarios

#### 1. Sandbox Connection Test
```
Test Case: Verify UPS API connection
1. Configure with UPS sandbox credentials
2. Request shipping rates for a sample shipment
3. Verify response contains rate data
Expected: Rates returned without errors
```

#### 2. Shipping Rate Calculation
```
Test Case: Calculate rates for cross-country shipment
Origin: New York (10001)
Destination: Los Angeles (90001)
Weight: 5 lbs
Dimensions: 10" x 8" x 6"

Expected Rates:
- UPS Ground: $12-18
- UPS 2-Day Air: $25-35
- UPS Next Day Air: $40-50
```

#### 3. Packing Algorithms
```
Test Cases:
1. Pack by Dimensions: Items fit in boxes based on size
2. Pack by One Item Per Package: Each item shipped separately
3. Pack by Volume: Items grouped by cubic volume

Verify: Rates vary based on packing method
```

#### 4. Weight Limit Enforcement
```
Test Case: Exceed maximum package weight (150 lbs)
Input: 200 lbs shipment
Expected: Error message or split into multiple packages
```

### XML Request Format

UPS uses XML for API communication:
```xml
<?xml version="1.0"?>
<AccessRequest xml:lang="en-US">
  <AccessLicenseNumber>ACCESS_KEY</AccessLicenseNumber>
  <UserId>USERNAME</UserId>
  <Password>PASSWORD</Password>
</AccessRequest>

<?xml version="1.0"?>
<RatingServiceSelectionRequest xml:lang="en-US">
  <Request>
    <TransactionReference>
      <CustomerContext>Bare Bones Rate Request</CustomerContext>
      <XpciVersion>1.0001</XpciVersion>
    </TransactionReference>
    <RequestOption>Shop</RequestOption>
  </Request>
  <Shipment>
    <!-- Shipper, ShipTo, ShipFrom, Package details -->
  </Shipment>
</RatingServiceSelectionRequest>
```

### Error Scenarios

| Error Code | Meaning | Handling |
|---|---|---|
| 111210 | Invalid Access License | Verify credentials |
| 250001 | Rate cannot be provided | Check address/dimensions |
| System timeout | Connection lost | Retry with exponential backoff |
| XML Parse error | Malformed response | Log and notify admin |

### Success Criteria

- ✓ Credentials validated at startup
- ✓ XML requests properly formatted
- ✓ API responses parsed correctly
- ✓ Rate calculations accurate
- ✓ Weight/dimension limits enforced
- ✓ Network errors handled gracefully
- ✓ Rates displayed in checkout
- ✓ Saturday delivery options handled

---

## FedEx Shipping Integration

### Overview

The FedEx shipping plugin calculates shipping rates using the FedEx Rate & Ship Web Service API (SOAP-based).

### Configuration

**Settings Location**: Admin Panel → Configuration → Shipping Rates → FedEx

**Required Settings**:
- **Account Number**: FedEx business account number
- **Meter Number**: FedEx meter identifier
- **Key**: FedEx API authentication key
- **Password**: FedEx API password
- **Use Sandbox**: Toggle for testing/production
- **Dropoff Type**: Regular Pickup, DropBox, Business Service Center, etc.
- **Packing Type**: By Dimensions, By Weight, or One Item Per Package

### Test Scenarios

#### 1. API Connection Test
```
Test Case: Connect to FedEx Web Service
1. Initialize RateRequest with valid credentials
2. Set shipment details
3. Call GetRates method
Expected: RateReply returned with available services
```

#### 2. Rate Calculation Tests
```
Test Cases:
1. Domestic (US-US) shipment
   Origin: 10001, Destination: 90001
   Expected: Ground, 2-Day, Overnight options

2. International shipment
   Origin: 10001 (US), Destination: Toronto (CA)
   Expected: International service options

3. Saturday delivery
   If shipment date is Saturday, rates automatically adjusted
```

#### 3. Residential vs Commercial Rates
```
Test Case: Verify residential surcharge applied
Setting: UseResidentialRates = true
Expected: Rates increase for residential delivery
```

#### 4. Insurance/Declared Value
```
Test Case: Insure high-value shipment
Declared Value: $500
Expected: Insurance amount included in rate calculation
```

### SOAP Request Format

FedEx uses SOAP Web Service (complex XML structure):
```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <GetRatesRequest xmlns="http://fedex.com/ws/rate/v20/">
      <WebAuthenticationDetail>
        <UserCredential>
          <Key>KEY</Key>
          <Password>PASSWORD</Password>
        </UserCredential>
      </WebAuthenticationDetail>
      <ClientDetail>
        <AccountNumber>ACCOUNT_NUMBER</AccountNumber>
        <MeterNumber>METER_NUMBER</MeterNumber>
      </ClientDetail>
      <RequestedShipment>
        <!-- Shipment, sender, recipient, packages -->
      </RequestedShipment>
    </GetRatesRequest>
  </soap:Body>
</soap:Envelope>
```

### Error Handling

| SOAP Fault | Cause | Solution |
|---|---|---|
| Authentication failed | Invalid credentials | Verify account/meter number |
| Service unavailable | FedEx API down | Retry later or show message |
| Invalid address | Address validation failed | Validate address format |
| Rate not available | Service not applicable | Show alternative services |

### Success Criteria

- ✓ Credentials properly loaded
- ✓ SOAP requests properly formatted
- ✓ SOAP responses parsed correctly
- ✓ Rate calculations accurate
- ✓ Dropoff type options working
- ✓ Residential surcharges applied
- ✓ Saturday delivery handled
- ✓ Network timeouts handled

---

## ECB Exchange Rate Integration

### Overview

The ECB (European Central Bank) Exchange Rate plugin retrieves daily currency exchange rates from the ECB's public XML feed.

### Configuration

**Settings Location**: Admin Panel → Configuration → Currencies → Exchange Rate Providers

**No credentials required** - Uses public ECB API

### Test Scenarios

#### 1. API Connection Test
```
Test Case: Fetch daily rates from ECB
Endpoint: http://www.ecb.int/stats/eurofxref/eurofxref-daily.xml
Expected: XML response with EUR rates
```

#### 2. XML Response Parsing
```
Test Case: Parse ECB XML structure
Response contains:
- Date (daily rates)
- Currency codes (USD, GBP, JPY, etc.)
- Exchange rates (decimal numbers)

Expected: All rates parsed correctly
```

#### 3. Currency Conversion
```
Test Case: Convert amounts between currencies
EUR = 1.00 (base)
USD = 1.0850
GBP = 0.8750

Convert $100 USD to EUR: 100 / 1.0850 = 92.17 EUR
Convert 100 GBP to EUR: 100 / 0.8750 = 114.29 EUR

Expected: Accurate calculations
```

#### 4. Error Handling
```
Test Cases:
1. Network unavailable: Gracefully handle, use cached rates
2. Malformed XML: Log error, notify admin
3. Timeout: Retry with backoff
4. Missing currency: Return appropriate error
```

### XML Response Example

```xml
<?xml version="1.0" encoding="UTF-8"?>
<Envelope xmlns="http://www.gesmes.org/xml/2002-08-01">
  <Cube>
    <Cube time="2024-01-15">
      <Cube currency="USD" rate="1.0850"/>
      <Cube currency="GBP" rate="0.8750"/>
      <Cube currency="JPY" rate="155.50"/>
      <Cube currency="CHF" rate="0.9230"/>
      <Cube currency="CAD" rate="1.4650"/>
      <Cube currency="AUD" rate="1.6150"/>
    </Cube>
  </Cube>
</Envelope>
```

### Success Criteria

- ✓ XML response fetched successfully
- ✓ XML parsed without errors
- ✓ All currency rates extracted
- ✓ Conversions calculated correctly
- ✓ Network errors handled gracefully
- ✓ Malformed responses detected
- ✓ Rates cached appropriately
- ✓ Admin notified on failures

---

## Facebook External Authentication

### Overview

The Facebook External Authentication plugin enables customers to log in using their Facebook account via OAuth 2.0.

### Configuration

**Settings Location**: Admin Panel → Configuration → External Authentication Methods → Facebook

**Required Settings**:
- **App ID**: Facebook Application ID (from Facebook Developer account)
- **App Secret**: Facebook Application Secret
- **Redirect URI**: `https://yourdomain.com/customer/externalauth-callback`

### Test Scenarios

#### 1. OAuth Flow Test
```
Test Case: Complete Facebook login flow
1. Click "Login with Facebook" button
2. Redirected to Facebook.com
3. User grants permissions
4. Redirected back to store with access token
5. User created/linked in nopCommerce

Expected: Seamless login, customer account created
```

#### 2. Scope Testing
```
Test Case: Verify OAuth scopes requested
Scopes: public_profile, email
Expected: Minimal permissions requested, transparent to user
```

#### 3. User Data Extraction
```
Test Case: Extract user info from Facebook
Retrieved data:
- ID (Facebook ID)
- Name
- Email
- Profile picture URL

Expected: Data mapped to nopCommerce customer record
```

#### 4. Error Scenarios
```
Test Cases:
1. User denies permissions: Show "Permission denied" message
2. Invalid App ID: Log error, show "Service unavailable"
3. Redirect URI mismatch: OAuth error - verify configuration
4. Network timeout: Retry or show error message
5. Token expired: Re-authenticate
```

### OAuth Request/Response

**OAuth Authorization Request**:
```
GET https://www.facebook.com/v18.0/dialog/oauth?
  client_id=YOUR_APP_ID
  &redirect_uri=https://yourdomain.com/customer/externalauth-callback
  &scope=public_profile,email
  &response_type=code
```

**Token Exchange**:
```
POST https://graph.facebook.com/v18.0/oauth/access_token
  client_id=YOUR_APP_ID
  &client_secret=YOUR_APP_SECRET
  &redirect_uri=https://yourdomain.com/customer/externalauth-callback
  &code=CODE_FROM_AUTHORIZATION
```

### Success Criteria

- ✓ OAuth configuration correct
- ✓ Authorization redirect works
- ✓ User grants permissions
- ✓ Token exchange succeeds
- ✓ User data retrieved correctly
- ✓ Customer account created/linked
- ✓ Permission denial handled gracefully
- ✓ Token expiration handled

---

## Configuration Management

### Environment-Specific Settings

#### Development (Sandbox)
```
PayPal.UseSandbox = true
UPS.UseSandbox = true
FedEx.UseSandbox = true
Facebook.AppId = development_app_id
```

#### Production (Live)
```
PayPal.UseSandbox = false
UPS.UseSandbox = false
FedEx.UseSandbox = false
Facebook.AppId = production_app_id
```

### Storing Credentials

**Best Practices**:
1. **Never hardcode credentials** in source code
2. **Use environment variables** for deployment
3. **Use secure configuration services** (Azure Key Vault, AWS Secrets Manager)
4. **Encrypt credentials** in database
5. **Rotate credentials** regularly
6. **Audit credential usage** via logging

**Example Configuration**:
```xml
<!-- web.config -->
<appSettings>
  <add key="PayPal.ClientId" value="${PAYPAL_CLIENT_ID}" />
  <add key="PayPal.ClientSecret" value="${PAYPAL_CLIENT_SECRET}" />
</appSettings>
```

### Testing Credentials

Contact each vendor to obtain:
- PayPal: Sandbox developer account
- UPS: Test account & credentials
- FedEx: Development account & Web Services key
- Facebook: Development App ID & Secret

---

## Error Handling Patterns

### HTTP Errors

```csharp
try
{
    // API call
    var response = await httpClient.GetAsync(endpoint);
    
    // Handle specific status codes
    switch (response.StatusCode)
    {
        case 401:
            throw new UnauthorizedAccessException("Invalid API credentials");
        case 429:
            throw new InvalidOperationException("Rate limit exceeded, retry later");
        case 502:
        case 503:
            throw new ServiceUnavailableException("API service temporarily unavailable");
        case 200:
            return await response.Content.ReadAsAsync<T>();
    }
}
catch (HttpRequestException ex)
{
    _logger.Error("API connection failed", ex);
    throw new NopException("Unable to connect to external service", ex);
}
catch (TimeoutException ex)
{
    _logger.Error("API request timed out", ex);
    throw new NopException("Service request timed out, please try again", ex);
}
```

### Response Parsing Errors

```csharp
try
{
    // XML parsing
    var doc = new XmlDocument();
    doc.LoadXml(responseContent);
    
    // JSON parsing
    var jObject = JObject.Parse(responseContent);
}
catch (XmlException ex)
{
    _logger.Error("XML parsing failed", ex);
    throw new NopException("Invalid response from API", ex);
}
catch (JsonReaderException ex)
{
    _logger.Error("JSON parsing failed", ex);
    throw new NopException("Invalid response from API", ex);
}
```

### Retry Logic

```csharp
public async Task<T> CallApiWithRetry<T>(Func<Task<T>> apiCall, int maxRetries = 3)
{
    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            return await apiCall();
        }
        catch (TimeoutException) when (attempt < maxRetries)
        {
            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)));
        }
    }
    
    throw new NopException("API call failed after maximum retries");
}
```

---

## Testing Checklist

### Pre-Testing
- [ ] All vendor sandbox credentials obtained
- [ ] Test environment configured
- [ ] Network connectivity to external APIs verified
- [ ] SSL/TLS certificates valid
- [ ] Logging configured

### PayPal Testing
- [ ] Sandbox connection succeeds
- [ ] Test payment processes successfully
- [ ] Payment status updates correctly
- [ ] Invalid credentials detected
- [ ] Network timeout handled
- [ ] Malformed responses handled
- [ ] Error messages display correctly
- [ ] Multiple currencies supported

### UPS Testing
- [ ] Sandbox connection succeeds
- [ ] Shipping rates calculated correctly
- [ ] Multiple packing methods work
- [ ] Weight limits enforced
- [ ] Dimensional calculations correct
- [ ] Error responses parsed
- [ ] International shipments work
- [ ] Rates display in checkout

### FedEx Testing
- [ ] Sandbox connection succeeds
- [ ] Shipping rates calculated
- [ ] Dropoff type options work
- [ ] Residential surcharge applied
- [ ] Saturday delivery handled
- [ ] SOAP responses parsed
- [ ] Error scenarios handled
- [ ] International services available

### ECB Exchange Rate Testing
- [ ] Public XML feed accessible
- [ ] XML parsed correctly
- [ ] All currencies extracted
- [ ] Conversions accurate
- [ ] Network errors handled
- [ ] Rates cached properly
- [ ] Admin notifications work
- [ ] Fallback handling

### Facebook OAuth Testing
- [ ] OAuth redirect works
- [ ] User permissions requested
- [ ] Token exchange succeeds
- [ ] User data retrieved
- [ ] Account linked/created
- [ ] Permission denial handled
- [ ] Timeout handled
- [ ] Redirect URI matches

### General Testing
- [ ] All APIs use HTTPS
- [ ] API versioning correct
- [ ] User-agent headers set
- [ ] Timeouts configured (20-60s)
- [ ] Retry logic working
- [ ] Errors logged appropriately
- [ ] Admin notifications functional
- [ ] No sensitive data in logs

---

## Running Tests

### Unit Tests

```bash
# Run all vendor integration tests
dotnet test Tests/Nop.Web.MVC.Tests/Nop.Web.MVC.Tests.csproj /p:TestCategory=VendorIntegration

# Run specific test class
dotnet test Tests/Nop.Web.MVC.Tests/Plugins/PayPalIntegrationTests.cs

# Run with logging
dotnet test Tests/Nop.Web.MVC.Tests/Plugins/VendorIntegrationTests.cs --logger "console;verbosity=detailed"
```

### Integration Tests (Against Sandbox APIs)

1. Configure sandbox credentials
2. Run integration test suite
3. Monitor API calls for errors
4. Verify responses in logs

### Manual Testing

1. Use checkout process with real test data
2. Monitor admin logs for errors
3. Verify order status updates
4. Check customer email notifications
5. Test error scenarios deliberately

---

## Troubleshooting

### Common Issues

**PayPal**:
- "Invalid Client ID" → Verify credentials in settings
- "Connection timeout" → Check network/proxy
- "Invalid JSON response" → Verify API endpoint version

**UPS**:
- "Invalid Access License" → Verify Access Key format
- "Rate cannot be provided" → Check address/dimensions valid
- "XML parsing error" → Verify response structure

**FedEx**:
- "Authentication failed" → Verify account/meter numbers
- "Service unavailable" → Check FedEx Web Services endpoint
- "SOAP fault" → Check request XML structure

**ECB**:
- "Connection failed" → Verify ECB URL accessible
- "XML parsing error" → Check XML namespace declarations
- "Missing currency" → Verify ECB supports requested currency

**Facebook**:
- "Redirect URI mismatch" → Verify exact URI in settings
- "Invalid app ID" → Check app not in development mode
- "Permission denied" → Normal user action, handle gracefully

### Logging

Enable detailed logging:
```xml
<nlog>
  <rules>
    <logger name="Nop.Plugin.Payments.PayPalDirect.*" minlevel="Debug" writeTo="debugFile" />
    <logger name="Nop.Plugin.Shipping.UPS.*" minlevel="Debug" writeTo="debugFile" />
    <logger name="Nop.Plugin.Shipping.Fedex.*" minlevel="Debug" writeTo="debugFile" />
  </rules>
</nlog>
```

---

## References

- [PayPal REST API Documentation](https://developer.paypal.com/docs/api/)
- [UPS Developer Kit](https://www.ups.com/upsdeveloperkit)
- [FedEx Web Services](https://developer.fedex.com/)
- [ECB Exchange Rates](https://www.ecb.europa.eu/stats/eurofxref/)
- [Facebook Login Documentation](https://developers.facebook.com/docs/facebook-login)

---

## Document Version

Version: 1.0
Last Updated: January 2024
Status: Complete
