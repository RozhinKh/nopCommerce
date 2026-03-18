# @Html.Raw() Comprehensive Inventory - nopCommerce 3.90

**Document Purpose:** Comprehensive tracking of all `@Html.Raw()` usage across Razor views to guide XSS vulnerability remediation during ASP.NET Core 9 migration.

**Date Created:** 2024
**Total Instances Found:** 89+

---

## Summary Statistics

| Category | Count | Legitimate HTML | Simple Text | Needs Investigation | Priority |
|----------|-------|-----------------|-------------|---------------------|----------|
| News Content | 4 | 4 | 0 | 0 | HIGH |
| Blog Content | 4 | 4 | 0 | 0 | HIGH |
| Product Content | 9 | 9 | 0 | 0 | HIGH |
| Topic/CMS Pages | 3 | 3 | 0 | 0 | HIGH |
| Catalog Descriptions | 3 | 3 | 0 | 0 | MEDIUM |
| Order/Cart Attributes | 15 | 0 | 0 | 15 | HIGH |
| Address Formatting | 4 | 0 | 0 | 4 | MEDIUM |
| Shipping Descriptions | 3 | 3 | 0 | 0 | LOW |
| JavaScript/JSON Output | 8 | N/A | 0 | 0 | CRITICAL |
| HTML Attributes | 8 | N/A | 0 | 0 | LOW |
| Captcha/Utilities | 7 | N/A | 0 | 0 | LOW |
| Admin Grid URLs | 10+ | N/A | 0 | 0 | LOW |
| Private Messages | 1 | 1 | 0 | 0 | HIGH |
| Notifications/Messages | 5 | 0 | 5 | 0 | HIGH |
| Product Specifications | 4 | 0 | 0 | 4 | MEDIUM |

---

## 1. NEWS CONTENT (4 instances)

### 1.1 News List - Short Description
- **File:** `src/Presentation/Nop.Web/Views/News/List.cshtml`
- **Line:** 27
- **Code:** `@Html.Raw(item.Short)`
- **Context:** News item summary in list view
- **Variable:** `item.Short` (NewsItemModel property)
- **Category:** News Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in NewsService/Factory
- **Notes:** User-generated rich text content from admin. Requires sanitization library (e.g., HtmlSanitizer).

### 1.2 HomePage News - Short Description
- **File:** `src/Presentation/Nop.Web/Views/News/HomePageNews.cshtml`
- **Line:** 18
- **Code:** `@Html.Raw(item.Short)`
- **Context:** News item summary on homepage
- **Variable:** `item.Short` (NewsItemModel property)
- **Category:** News Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing (homepage)
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in NewsService/Factory
- **Notes:** Same as 1.1 - shared model property.

### 1.3 News Item - Full Description
- **File:** `src/Presentation/Nop.Web/Views/News/NewsItem.cshtml`
- **Line:** 24
- **Code:** `@Html.Raw(Model.Full)`
- **Context:** Full news article body
- **Variable:** `Model.Full` (NewsItemModel property)
- **Category:** News Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in NewsService/Factory
- **Notes:** Full article content from admin rich text editor.

### 1.4 News Comment - Formatted Text
- **File:** `src/Presentation/Nop.Web/Views/News/NewsItem.cshtml`
- **Line:** 122
- **Code:** `@Html.Raw(Nop.Core.Html.HtmlHelper.FormatText(comment.CommentText, false, true, false, false, false, false))`
- **Context:** User-submitted comment display
- **Variable:** `comment.CommentText` processed through FormatText
- **Category:** News Content (User-Generated)
- **Legitimate HTML:** PARTIALLY - FormatText converts line breaks to `<br/>` tags
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Review FormatText() implementation - ensure it properly escapes HTML first, then adds formatting
- **Notes:** User-generated content. FormatText parameters: (text, stripTags=false, convertPlainTextToHtml=true, allowHtml=false, allowBBCode=false, resolveLinks=false, addNoFollowTag=false)

---

## 2. BLOG CONTENT (4 instances)

### 2.1 Blog Post - Full Body
- **File:** `src/Presentation/Nop.Web/Views/Blog/BlogPost.cshtml`
- **Line:** 32
- **Code:** `@Html.Raw(Model.Body)`
- **Context:** Full blog post content
- **Variable:** `Model.Body` (BlogPostModel property)
- **Category:** Blog Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in BlogService/Factory
- **Notes:** Admin-generated rich text content.

### 2.2 Blog List - Body/Overview
- **File:** `src/Presentation/Nop.Web/Views/Blog/List.cshtml`
- **Line:** 52
- **Code:** `@Html.Raw(!String.IsNullOrEmpty(item.BodyOverview) ? item.BodyOverview : item.Body)`
- **Context:** Blog post summary in list
- **Variable:** `item.BodyOverview` or `item.Body`
- **Category:** Blog Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization
- **Notes:** Admin-generated rich text content.

### 2.3 Blog Comment - Formatted Text
- **File:** `src/Presentation/Nop.Web/Views/Blog/BlogPost.cshtml`
- **Line:** 140
- **Code:** `@Html.Raw(Nop.Core.Html.HtmlHelper.FormatText(comment.CommentText, false, true, false, false, false, false))`
- **Context:** User-submitted blog comment
- **Variable:** `comment.CommentText` processed through FormatText
- **Category:** Blog Content (User-Generated)
- **Legitimate HTML:** PARTIALLY - FormatText converts line breaks
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Review FormatText() implementation - ensure proper escaping before formatting
- **Notes:** Same FormatText usage as News comments.

### 2.4 Blog Post - Captcha
- **File:** `src/Presentation/Nop.Web/Views/Blog/BlogPost.cshtml`
- **Line:** 87
- **Code:** `@Html.Raw(Html.GenerateCaptcha())`
- **Context:** Captcha control in comment form
- **Variable:** Helper method output
- **Category:** Utility/Helper
- **Legitimate HTML:** YES - Trusted helper method
- **Exposure:** Public-facing
- **Priority:** LOW
- **Remediation:** No action needed - trusted framework helper
- **Notes:** GenerateCaptcha() returns safe HTML.

---

## 3. PRODUCT CONTENT (9 instances)

### 3.1 Product Box - Short Description
- **File:** `src/Presentation/Nop.Web/Views/Shared/_ProductBox.cshtml`
- **Line:** 56
- **Code:** `@Html.Raw(Model.ShortDescription)`
- **Context:** Product summary in product listings/grid
- **Variable:** `Model.ShortDescription` (ProductOverviewModel property)
- **Category:** Product Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing (high traffic)
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in ProductFactory
- **Notes:** Admin-generated product description.

### 3.2 Product Details - Short Description
- **File:** `src/Presentation/Nop.Web/Views/Product/ProductTemplate.Simple.cshtml`
- **Line:** 74
- **Code:** `@Html.Raw(Model.ShortDescription)`
- **Context:** Product short description on detail page
- **Variable:** `Model.ShortDescription` (ProductDetailsModel property)
- **Category:** Product Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in ProductFactory
- **Notes:** Admin-generated product description.

### 3.3 Product Details - Full Description
- **File:** `src/Presentation/Nop.Web/Views/Product/ProductTemplate.Simple.cshtml`
- **Line:** 138
- **Code:** `@Html.Raw(Model.FullDescription)`
- **Context:** Full product description on detail page
- **Variable:** `Model.FullDescription` (ProductDetailsModel property)
- **Category:** Product Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in ProductFactory
- **Notes:** Admin-generated detailed product description.

### 3.4 Product Attribute - Description
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductAttributes.cshtml`
- **Line:** 26
- **Code:** `@Html.Raw(attribute.Description)`
- **Context:** Product attribute description text
- **Variable:** `attribute.Description`
- **Category:** Product Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization
- **Notes:** Admin-configured attribute descriptions.

### 3.5 Product Attribute - Allowed Extensions (JavaScript)
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductAttributes.cshtml`
- **Line:** 208
- **Code:** `allowedExtensions: [@Html.Raw(allowedFileExtensions)]`
- **Context:** JavaScript configuration for file upload
- **Variable:** `allowedFileExtensions` (constructed from attribute.AllowedFileExtensions)
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript array
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Replace with JSON serialization: `@Json.Serialize(attribute.AllowedFileExtensions)` (ASP.NET Core)
- **Notes:** Currently constructs JavaScript array manually. Code: `string.Join(", ", attribute.AllowedFileExtensions.Select(x => "'" + x.Trim() + "'"))`

### 3.6 Product Attribute - Conditional HTML Attributes
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductAttributes.cshtml`
- **Lines:** 35, 74, 106, 255, 292
- **Code:** Multiple instances like `@(condition ? @Html.Raw("onclick=\"...\"") : null)`
- **Context:** Conditional HTML attribute rendering
- **Variable:** Various - onchange, onclick, disabled, class attributes
- **Category:** HTML Attributes
- **Legitimate HTML:** N/A - Attribute injection
- **Exposure:** Public-facing
- **Priority:** LOW
- **Remediation:** Use Razor conditional attribute syntax (ASP.NET Core handles this natively)
- **Notes:** ASP.NET Core Razor automatically handles conditional attributes without Html.Raw().

### 3.7 Product Specifications - Value Raw
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductSpecifications.cshtml`
- **Lines:** 26, 31
- **Code:** `@Html.Raw(item.ValueRaw)`
- **Context:** Product specification attribute value display
- **Variable:** `item.ValueRaw`
- **Category:** Product Specifications
- **Legitimate HTML:** MAYBE - Depends on data source
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE - Check if ValueRaw contains HTML or plain text. If plain text, remove Html.Raw()
- **Notes:** Line 31 also uses in title attribute - CRITICAL if contains user input.

### 3.8 Compare Products - Specifications
- **File:** `src/Presentation/Nop.Web/Views/Product/CompareProducts.cshtml`
- **Lines:** 91, 111, 116
- **Code:** `@Html.Raw(product.ShortDescription)` and `@Html.Raw(foundProductSpec.ValueRaw)`
- **Context:** Product comparison table
- **Variable:** ShortDescription and specification values
- **Category:** Product Content
- **Legitimate HTML:** YES (ShortDescription), MAYBE (ValueRaw)
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Sanitize ShortDescription; investigate ValueRaw usage
- **Notes:** Multiple products compared side-by-side.

### 3.9 Product Attributes - Dynamic Scripts
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductAttributes.cshtml`
- **Lines:** 409, 461
- **Code:** `url: '@Html.Raw(Url.Action(...))'` and `@Html.Raw(attributeChangeScriptsBuilder.ToString())`
- **Context:** JavaScript configuration and dynamic script injection
- **Variable:** URL strings and StringBuilder output
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript code
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Line 409: No Html.Raw needed for URL. Line 461: Review script builder for XSS
- **Notes:** Line 461 outputs dynamically built JavaScript - HIGH RISK if includes user data.

---

## 4. TOPIC/CMS PAGES (3 instances)

### 4.1 Topic Details - Body
- **File:** `src/Presentation/Nop.Web/Views/Topic/TopicDetails.cshtml`
- **Line:** 97
- **Code:** `@Html.Raw(Model.Body)`
- **Context:** CMS page content
- **Variable:** `Model.Body` (TopicModel property)
- **Category:** Topic/CMS Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** HIGH
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in TopicService/Factory
- **Notes:** Admin-managed CMS content. Used for static pages, legal notices, etc.

### 4.2 Topic Block - Body (Desktop)
- **File:** `src/Presentation/Nop.Web/Views/Topic/TopicBlock.cshtml`
- **Line:** 66
- **Code:** `@Html.Raw(Model.Body)`
- **Context:** Topic block widget (desktop view)
- **Variable:** `Model.Body`
- **Category:** Topic/CMS Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization
- **Notes:** Widget/block rendering of topic content.

### 4.3 Topic Block - Body (Mobile)
- **File:** `src/Presentation/Nop.Web/Views/Topic/TopicBlock.cshtml`
- **Line:** 80
- **Code:** `@Html.Raw(Model.Body)`
- **Context:** Topic block widget (mobile view)
- **Variable:** `Model.Body`
- **Category:** Topic/CMS Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing (mobile)
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization
- **Notes:** Same content, different viewport.

---

## 5. CATALOG DESCRIPTIONS (3 instances)

### 5.1 Category Description
- **File:** `src/Presentation/Nop.Web/Views/Catalog/CategoryTemplate.ProductsInGridOrLines.cshtml`
- **Line:** 67
- **Code:** `@Html.Raw(Model.Description)`
- **Context:** Category description header
- **Variable:** `Model.Description` (CategoryModel property)
- **Category:** Catalog Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in CatalogFactory
- **Notes:** Admin-managed category descriptions.

### 5.2 Manufacturer Description
- **File:** `src/Presentation/Nop.Web/Views/Catalog/ManufacturerTemplate.ProductsInGridOrLines.cshtml`
- **Line:** 33
- **Code:** `@Html.Raw(Model.Description)`
- **Context:** Manufacturer description header
- **Variable:** `Model.Description` (ManufacturerModel property)
- **Category:** Catalog Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in CatalogFactory
- **Notes:** Admin-managed manufacturer descriptions.

### 5.3 Vendor Description
- **File:** `src/Presentation/Nop.Web/Views/Catalog/Vendor.cshtml`
- **Line:** 33
- **Code:** `@Html.Raw(Model.Description)`
- **Context:** Vendor description header
- **Variable:** `Model.Description` (VendorModel property)
- **Category:** Catalog Content
- **Legitimate HTML:** YES - Rich text editor content
- **Exposure:** Public-facing
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization in CatalogFactory
- **Notes:** Vendor-managed or admin-managed descriptions.

---

## 6. ORDER/CART ATTRIBUTES (15 instances)

### 6.1 Order Details - Billing Address Custom Attributes
- **File:** `src/Presentation/Nop.Web/Views/Order/Details.cshtml`
- **Line:** 142
- **Code:** `@Html.Raw(Model.BillingAddress.FormattedCustomAddressAttributes)`
- **Context:** Order billing address custom attributes display
- **Variable:** `Model.BillingAddress.FormattedCustomAddressAttributes`
- **Category:** Address/Order Attributes
- **Legitimate HTML:** INVESTIGATE - Depends on formatting implementation
- **Exposure:** Customer-facing (own order only)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE FormattedCustomAddressAttributes generation - may contain user input
- **Notes:** Custom address fields - potential XSS if not sanitized during formatting.

### 6.2 Order Details - Shipping Address Custom Attributes
- **File:** `src/Presentation/Nop.Web/Views/Order/Details.cshtml`
- **Line:** 283
- **Code:** `@Html.Raw(Model.ShippingAddress.FormattedCustomAddressAttributes)`
- **Context:** Order shipping address custom attributes display
- **Variable:** `Model.ShippingAddress.FormattedCustomAddressAttributes`
- **Category:** Address/Order Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own order only)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - Same as 6.1
- **Notes:** Same concern as billing address.

### 6.3 Order Details - Order Notes
- **File:** `src/Presentation/Nop.Web/Views/Order/Details.cshtml`
- **Line:** 457
- **Code:** `@Html.Raw(item.Note)`
- **Context:** Order notes display (visible to customer)
- **Variable:** `item.Note` (OrderNote)
- **Category:** Order Notes
- **Legitimate HTML:** INVESTIGATE - Admin-entered, but may contain customer service notes
- **Exposure:** Customer-facing
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - Check if notes need HTML formatting or should be plain text
- **Notes:** Order notes created by admin/system - likely should be plain text only.

### 6.4-6.6 Order Details - Product Attributes & Rental Info
- **File:** `src/Presentation/Nop.Web/Views/Order/Details.cshtml`
- **Lines:** 534, 540, 589
- **Code:** `@Html.Raw(item.AttributeInfo)`, `@Html.Raw(item.RentalInfo)`, `@Html.Raw(Model.CheckoutAttributeInfo)`
- **Context:** Order line item details
- **Variable:** AttributeInfo, RentalInfo, CheckoutAttributeInfo
- **Category:** Order/Product Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own order)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE how these "Info" properties are formatted - likely contain HTML from attribute formatting
- **Notes:** These are formatted representations of product/checkout attributes.

### 6.7-6.10 Shopping Cart - Various Attributes
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/OrderSummary.cshtml`
- **Lines:** 119, 125, 131, 227
- **Code:** `@Html.Raw(item.AttributeInfo)`, `@Html.Raw(item.RecurringInfo)`, `@Html.Raw(item.RentalInfo)`, `@Html.Raw(Model.CheckoutAttributeInfo)`
- **Context:** Shopping cart item display
- **Variable:** AttributeInfo, RecurringInfo, RentalInfo, CheckoutAttributeInfo
- **Category:** Cart/Product Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own cart)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE attribute formatting logic
- **Notes:** Similar to order details - formatted attribute display.

### 6.11-6.13 Wishlist - Product Attributes
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/Wishlist.cshtml`
- **Lines:** 146, 152, 158
- **Code:** `@Html.Raw(item.AttributeInfo)`, `@Html.Raw(item.RecurringInfo)`, `@Html.Raw(item.RentalInfo)`
- **Context:** Wishlist item display
- **Variable:** AttributeInfo, RecurringInfo, RentalInfo
- **Category:** Cart/Product Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own wishlist)
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE - Same as cart/order
- **Notes:** Same formatted attributes in wishlist context.

### 6.14-6.15 Checkout - Address Custom Attributes
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/_OrderReviewData.cshtml`
- **Lines:** 80, 197
- **Code:** `@Html.Raw(Model.BillingAddress.FormattedCustomAddressAttributes)`, `@Html.Raw(Model.ShippingAddress.FormattedCustomAddressAttributes)`
- **Context:** Order review step in checkout
- **Variable:** FormattedCustomAddressAttributes
- **Category:** Address Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own checkout)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - Same as order address attributes
- **Notes:** Checkout review before order placement.

---

## 7. ADDRESS FORMATTING (4 instances)

### 7.1 Customer Addresses - Custom Attributes
- **File:** `src/Presentation/Nop.Web/Views/Customer/Addresses.cshtml`
- **Line:** 113
- **Code:** `@Html.Raw(address.FormattedCustomAddressAttributes)`
- **Context:** Customer address book display
- **Variable:** `address.FormattedCustomAddressAttributes`
- **Category:** Address Formatting
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own addresses)
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE FormattedCustomAddressAttributes - likely plain text that should be encoded
- **Notes:** Customer's saved addresses.

### 7.2-7.3 Checkout Shipping Address - Custom Attributes
- **File:** `src/Presentation/Nop.Web/Views/Checkout/ShippingAddress.cshtml`
- **Line:** 292
- **Code:** `@Html.Raw(item.FormattedCustomAddressAttributes)`
- **Context:** Shipping address selection in checkout
- **Variable:** `item.FormattedCustomAddressAttributes`
- **Category:** Address Formatting
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (checkout)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - Critical path in checkout flow
- **Notes:** Address selection during checkout.

### 7.4 Flyout Shopping Cart - Mini Cart Attribute
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/FlyoutShoppingCart.cshtml`
- **Line:** 37
- **Code:** `@Html.Raw(item.AttributeInfo)`
- **Context:** Mini shopping cart dropdown/flyout
- **Variable:** `item.AttributeInfo`
- **Category:** Cart Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Public-facing (high visibility)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - Same as other AttributeInfo instances
- **Notes:** Flyout cart is highly visible component.

---

## 8. SHIPPING DESCRIPTIONS (3 instances)

### 8.1 Shipping Method - Description
- **File:** `src/Presentation/Nop.Web/Views/Checkout/ShippingMethod.cshtml`
- **Line:** 36
- **Code:** `@Html.Raw(shippingMethod.Description)`
- **Context:** Shipping method selection display
- **Variable:** `shippingMethod.Description`
- **Category:** Shipping Content
- **Legitimate HTML:** MAYBE - Admin-configured
- **Exposure:** Customer-facing (checkout)
- **Priority:** LOW
- **Remediation:** INVESTIGATE - Likely admin-configured, may support HTML formatting
- **Notes:** Shipping method descriptions during checkout.

### 8.2 OPC Shipping Methods - Description
- **File:** `src/Presentation/Nop.Web/Views/Checkout/OpcShippingMethods.cshtml`
- **Line:** 20
- **Code:** `@Html.Raw(shippingMethod.Description)`
- **Context:** One-page checkout shipping method
- **Variable:** `shippingMethod.Description`
- **Category:** Shipping Content
- **Legitimate HTML:** MAYBE
- **Exposure:** Customer-facing (checkout)
- **Priority:** LOW
- **Remediation:** INVESTIGATE - Same as 8.1
- **Notes:** One-page checkout variant.

### 8.3 Estimate Shipping Result - Description
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/_EstimateShippingResult.cshtml`
- **Line:** 13
- **Code:** `@Html.Raw(shippingOption.Description)`
- **Context:** Shipping estimate results popup
- **Variable:** `shippingOption.Description`
- **Category:** Shipping Content
- **Legitimate HTML:** MAYBE
- **Exposure:** Customer-facing
- **Priority:** LOW
- **Remediation:** INVESTIGATE - Same as 8.1
- **Notes:** Shipping estimate feature.

---

## 9. JAVASCRIPT/JSON OUTPUT (8 instances)

### 9.1-9.3 Notifications - JavaScript Arrays
- **File:** `src/Presentation/Nop.Web/Views/Shared/_Notifications.cshtml`
- **Lines:** 41, 50, 59
- **Code:** `var msg = [ @Html.Raw("'" + string.Join("', '", successMessages.Select(x => HttpUtility.JavaScriptStringEncode(x)).ToList()) + "'")];`
- **Context:** JavaScript notification message arrays
- **Variable:** successMessages, errorMessages, warningMessages (encoded)
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript array
- **Exposure:** All pages
- **Priority:** CRITICAL
- **Remediation:** Replace with JSON serialization in ASP.NET Core: `var msg = @Json.Serialize(successMessages);`
- **Notes:** Currently uses JavaScriptStringEncode which is correct, but JSON serialization is cleaner. XSS risk is LOW due to encoding.

### 9.4 Header Links - Alert Message
- **File:** `src/Presentation/Nop.Web/Views/Common/HeaderLinks.cshtml`
- **Line:** 50
- **Code:** `displayPopupNotification('@Html.Raw(HttpUtility.JavaScriptStringEncode(Model.AlertMessage))', 'success', false);`
- **Context:** JavaScript alert display
- **Variable:** `Model.AlertMessage` (JavaScriptStringEncoded)
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript string
- **Exposure:** All pages
- **Priority:** MEDIUM
- **Remediation:** Use JSON serialization: `displayPopupNotification(@Json.Serialize(Model.AlertMessage), 'success', false);`
- **Notes:** Currently properly encoded. Low XSS risk.

### 9.5 Search Box - JavaScript Alert
- **File:** `src/Presentation/Nop.Web/Views/Catalog/SearchBox.cshtml`
- **Line:** 13
- **Code:** `alert('@Html.Raw(HttpUtility.JavaScriptStringEncode(T("Search.EnterSearchTerms").Text))');`
- **Context:** Search validation alert message
- **Variable:** Localized text resource (JavaScriptStringEncoded)
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript string
- **Exposure:** Public-facing
- **Priority:** LOW
- **Remediation:** Use JSON serialization for consistency
- **Notes:** Localized resource - no XSS risk. Already encoded.

### 9.6 Customer Register - Privacy Policy Alert
- **File:** `src/Presentation/Nop.Web/Views/Customer/Register.cshtml`
- **Line:** 370
- **Code:** `alert('@Html.Raw(HttpUtility.JavaScriptStringEncode(T("Account.Fields.AcceptPrivacyPolicy.Required").Text))');`
- **Context:** Registration validation alert
- **Variable:** Localized text resource (JavaScriptStringEncoded)
- **Category:** JavaScript/JSON Output
- **Legitimate HTML:** N/A - JavaScript string
- **Exposure:** Public registration page
- **Priority:** LOW
- **Remediation:** Use JSON serialization for consistency
- **Notes:** Localized resource - no XSS risk.

### 9.7 Private Messages Index - jQuery Tabs
- **File:** `src/Presentation/Nop.Web/Views/PrivateMessages/Index.cshtml`
- **Line:** 22
- **Code:** `$("#tabs").tabs()@Html.Raw(selectSentTab);`
- **Context:** jQuery tabs initialization with optional tab selection
- **Variable:** `selectSentTab` (likely JavaScript code fragment)
- **Category:** JavaScript Code Injection
- **Legitimate HTML:** N/A - JavaScript
- **Exposure:** Authenticated users only
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE - Review how selectSentTab is constructed. May be XSS vector if not carefully built.
- **Notes:** Dynamic JavaScript injection - potential risk depending on implementation.

### 9.8 Flyout Shopping Cart - Items Link
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/FlyoutShoppingCart.cshtml`
- **Line:** 12
- **Code:** `@Html.Raw(string.Format(T("ShoppingCart.Mini.ItemsText").Text, string.Format("<a href=\"{0}\">{1}</a>", Url.RouteUrl("ShoppingCart"), ...)))`
- **Context:** Mini cart header text with link
- **Variable:** Formatted string with anchor tag
- **Category:** Simple Text with HTML
- **Legitimate HTML:** YES - Safe constructed HTML
- **Exposure:** Public-facing (all pages)
- **Priority:** LOW
- **Remediation:** Refactor to use Razor syntax instead of string formatting: `<text>@T(...) <a href="@Url.RouteUrl(...)">@T(...)</a></text>`
- **Notes:** Safe because all values are server-controlled, but poor practice.

---

## 10. HTML ATTRIBUTES (8 instances)

### 10.1-10.5 Checkout Progress - Conditional Classes and Hrefs
- **File:** `src/Presentation/Nop.Web/Views/Checkout/CheckoutProgress.cshtml`
- **Lines:** 7, 9, 10, 12, 13
- **Code:** Various conditional attribute rendering like `<a @(condition ? @Html.Raw("href=\"...\"") : null)>` and `<li @(condition ? @Html.Raw("class=\"active\"") : @Html.Raw("class=\"inactive\""))>`
- **Context:** Checkout progress indicator step styling/linking
- **Variable:** N/A - Conditional attributes
- **Category:** HTML Attributes (Conditional)
- **Legitimate HTML:** N/A - Attribute management
- **Exposure:** Customer-facing (checkout)
- **Priority:** LOW
- **Remediation:** Use ASP.NET Core Razor syntax - conditional attributes work natively without Html.Raw()
- **Notes:** ASP.NET Core Razor handles conditional attributes automatically.

### 10.6-10.8 Product Attributes - Conditional onclick/class
- **File:** `src/Presentation/Nop.Web/Views/Product/_ProductAttributes.cshtml`
- **Lines:** 255, 292
- **Code:** `<li @(attributeValue.IsPreSelected ? @Html.Raw(" class=\"selected-value\"") : null)>`
- **Context:** Product attribute color/image squares styling
- **Variable:** N/A - Conditional CSS class
- **Category:** HTML Attributes (Conditional)
- **Legitimate HTML:** N/A
- **Exposure:** Public-facing
- **Priority:** LOW
- **Remediation:** Use ASP.NET Core conditional attribute syntax
- **Notes:** Native Razor support in Core.

---

## 11. CAPTCHA/UTILITIES (7 instances)

### 11.1-11.6 Captcha Generation
- **Files:** News/NewsItem.cshtml (66), Blog/BlogPost.cshtml (87), Customer/Login.cshtml (101), Customer/Register.cshtml (350), Common/ContactUs.cshtml (66), Common/ContactVendor.cshtml (65)
- **Code:** `@Html.Raw(Html.GenerateCaptcha())`
- **Context:** Captcha control rendering in various forms
- **Variable:** Helper method output
- **Category:** Utility/Helper
- **Legitimate HTML:** YES - Trusted helper
- **Exposure:** Various public forms
- **Priority:** LOW
- **Remediation:** No action needed - trusted framework helper
- **Notes:** GenerateCaptcha() returns safe HTML markup for captcha control.

### 11.7 Honeypot Input
- **File:** `src/Presentation/Nop.Web/Views/Customer/Register.cshtml`
- **Line:** 355
- **Code:** `@Html.Raw(Html.GenerateHoneypotInput())`
- **Context:** Anti-spam honeypot field
- **Variable:** Helper method output
- **Category:** Utility/Helper
- **Legitimate HTML:** YES - Trusted helper
- **Exposure:** Registration form
- **Priority:** LOW
- **Remediation:** No action needed - trusted framework helper
- **Notes:** Generates hidden honeypot field for bot detection.

---

## 12. ADMIN GRID URLS (10+ instances)

### 12.1-12.10+ Admin DataTables URLs
- **Files:** Multiple admin views (EmailAccount/List.cshtml, ReturnRequest/List.cshtml, AddressAttribute/ListBlock.cshtml, News/List.cshtml, News/Comments.cshtml, Widget/List.cshtml, etc.)
- **Lines:** Various
- **Code:** `url: "@Html.Raw(Url.Action("List", "Controller"))",`
- **Context:** DataTables/Kendo Grid AJAX URL configuration
- **Variable:** Url.Action() output
- **Category:** JavaScript/JSON Configuration
- **Legitimate HTML:** N/A - URL string in JavaScript
- **Exposure:** Admin-only
- **Priority:** LOW
- **Remediation:** No Html.Raw() needed - Url.Action() output is already safe. Remove Html.Raw() wrapper.
- **Notes:** Admin backend grids. No XSS risk but unnecessary Html.Raw().

---

## 13. PRIVATE MESSAGES (1 instance)

### 13.1 View Private Message - Message Content
- **File:** `src/Presentation/Nop.Web/Views/PrivateMessages/ViewPM.cshtml`
- **Line:** 33
- **Code:** `@Html.Raw(Model.Message)`
- **Context:** Private message content display
- **Variable:** `Model.Message` (PrivateMessageModel property)
- **Category:** User-Generated Content
- **Legitimate HTML:** INVESTIGATE - User-to-user messages
- **Exposure:** Authenticated users (own messages)
- **Priority:** HIGH
- **Remediation:** INVESTIGATE - User-generated content should be sanitized or plain text only
- **Notes:** Private messages between customers - HIGH XSS RISK if not sanitized.

---

## 14. NOTIFICATIONS/MESSAGES (5 instances)

### 14.1 Return Request Title - Formatted String
- **File:** `src/Presentation/Nop.Web/Views/ReturnRequest/ReturnRequest.cshtml`
- **Line:** 13
- **Code:** `@Html.Raw(string.Format(T("ReturnRequests.Title").Text, Url.RouteUrl("OrderDetails", ...), Model.CustomOrderNumber))`
- **Context:** Return request page title with order link
- **Variable:** Formatted localized string with URL and order number
- **Category:** Simple Text with HTML
- **Legitimate HTML:** YES - Safe constructed HTML
- **Exposure:** Customer-facing (own returns)
- **Priority:** LOW
- **Remediation:** Refactor to use Razor syntax instead of string.Format with HTML
- **Notes:** Safe because all values are server-controlled.

### 14.2-14.3 Return Request - Attribute Info & Allowed Extensions
- **File:** `src/Presentation/Nop.Web/Views/ReturnRequest/ReturnRequest.cshtml`
- **Lines:** 60, 167
- **Code:** `@Html.Raw(item.AttributeInfo)` and `allowedExtensions: [@Html.Raw(allowedFileExtensions)]`
- **Context:** Return request item attributes and file upload config
- **Variable:** item.AttributeInfo, allowedFileExtensions
- **Category:** Attributes / JavaScript Config
- **Legitimate HTML:** INVESTIGATE (60), N/A (167)
- **Exposure:** Customer-facing (return process)
- **Priority:** MEDIUM
- **Remediation:** Line 60: Investigate AttributeInfo formatting. Line 167: Use JSON serialization.
- **Notes:** Similar to other AttributeInfo instances.

### 14.4 Return Request Comments - Formatted Text
- **File:** `src/Presentation/Nop.Web/Views/ReturnRequest/CustomerReturnRequests.cshtml`
- **Line:** 61
- **Code:** `@Html.Raw(Nop.Core.Html.HtmlHelper.FormatText(item.Comments, false, true, false, false, false, false))`
- **Context:** Return request comments display
- **Variable:** `item.Comments` processed through FormatText
- **Category:** User-Generated Content
- **Legitimate HTML:** PARTIALLY - FormatText formatting
- **Exposure:** Customer-facing (own return requests)
- **Priority:** HIGH
- **Remediation:** Review FormatText() - ensure proper escaping before line break conversion
- **Notes:** User-entered return request comments.

### 14.5 Shipment Details - Attribute Info & Rental Info
- **File:** `src/Presentation/Nop.Web/Views/Order/ShipmentDetails.cshtml`
- **Lines:** 184, 190
- **Code:** `@Html.Raw(item.AttributeInfo)`, `@Html.Raw(item.RentalInfo)`
- **Context:** Shipment item details
- **Variable:** AttributeInfo, RentalInfo
- **Category:** Order/Product Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own shipments)
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE - Same as other AttributeInfo instances
- **Notes:** Shipment tracking page.

---

## 15. CUSTOMER CONTENT (3 instances)

### 15.1 User Agreement - Agreement Text
- **File:** `src/Presentation/Nop.Web/Views/Customer/UserAgreement.cshtml`
- **Line:** 32
- **Code:** `@Html.Raw(Model.UserAgreementText)`
- **Context:** Terms of service / user agreement page
- **Variable:** `Model.UserAgreementText`
- **Category:** Legal/CMS Content
- **Legitimate HTML:** YES - Admin-managed legal text
- **Exposure:** Public-facing (registration flow)
- **Priority:** MEDIUM
- **Remediation:** Keep Html.Raw() but ensure server-side HTML sanitization
- **Notes:** Legal/terms content - typically requires HTML formatting.

### 15.2 Downloadable Products - Product Attributes
- **File:** `src/Presentation/Nop.Web/Views/Customer/DownloadableProducts.cshtml`
- **Line:** 63
- **Code:** `@Html.Raw(item.ProductAttributes)`
- **Context:** Customer's downloadable products list
- **Variable:** `item.ProductAttributes`
- **Category:** Product Attributes
- **Legitimate HTML:** INVESTIGATE
- **Exposure:** Customer-facing (own downloads)
- **Priority:** MEDIUM
- **Remediation:** INVESTIGATE - Formatted product attributes
- **Notes:** Digital product downloads page.

### 15.3 Email Wishlist - Captcha
- **File:** `src/Presentation/Nop.Web/Views/ShoppingCart/EmailWishlist.cshtml`
- **Line:** 52
- **Code:** `@Html.Raw(Html.GenerateCaptcha())`
- **Context:** Email wishlist form captcha
- **Variable:** Helper method output
- **Category:** Utility/Helper
- **Legitimate HTML:** YES - Trusted helper
- **Exposure:** Customer-facing
- **Priority:** LOW
- **Remediation:** No action needed
- **Notes:** Captcha helper.

---

## 16. MISCELLANEOUS (2 instances)

### 16.1 Filter Price Box - Range Text
- **File:** `src/Presentation/Nop.Web/Views/Catalog/_FilterPriceBox.cshtml`
- **Line:** 21
- **Code:** `<text>@Html.Raw(rangeText)</text>`
- **Context:** Price filter range display
- **Variable:** `rangeText` (local variable, likely formatted string)
- **Category:** Simple Text / Formatted
- **Legitimate HTML:** MAYBE
- **Exposure:** Public-facing (catalog)
- **Priority:** LOW
- **Remediation:** INVESTIGATE - Check rangeText construction. Likely safe formatted price range.
- **Notes:** Price range filter display text.

### 16.2 Admin News RSS - News Summary
- **File:** `src/Presentation/Nop.Web/Administration/Views/Home/NopCommerceNews.cshtml`
- **Line:** 52
- **Code:** `@Html.Raw(item.Summary)`
- **Context:** nopCommerce news feed display in admin dashboard
- **Variable:** `item.Summary` (external RSS feed content)
- **Category:** External Content
- **Legitimate HTML:** YES - But external source
- **Exposure:** Admin-only
- **Priority:** MEDIUM
- **Remediation:** Sanitize external RSS content before rendering
- **Notes:** Displays nopCommerce.com news feed - external HTML content.

---

## REMEDIATION PRIORITY SUMMARY

### CRITICAL (Immediate Action Required)
1. **JavaScript/JSON Output (9.1-9.3)**: Replace notification array construction with JSON serialization
   - Files: _Notifications.cshtml (lines 41, 50, 59)
   - Risk: Manual JavaScript array construction
   - Action: Use `@Json.Serialize(messages)` in ASP.NET Core

### HIGH (Address in Current Sprint)
2. **User-Generated Content with FormatText** (1.4, 2.3, 14.4)
   - Files: News/NewsItem.cshtml, Blog/BlogPost.cshtml, ReturnRequest/CustomerReturnRequests.cshtml
   - Risk: User comments may not be properly escaped before formatting
   - Action: Review/audit FormatText() implementation to ensure HTML escaping before line break conversion

3. **Private Messages** (13.1)
   - File: PrivateMessages/ViewPM.cshtml (line 33)
   - Risk: User-to-user messaging with no apparent sanitization
   - Action: Implement HTML sanitization or convert to plain text only

4. **Order/Cart Formatted Attributes** (6.1-6.15)
   - Multiple files: Order/Details.cshtml, ShoppingCart/*.cshtml
   - Risk: FormattedCustomAddressAttributes, AttributeInfo may contain unsanitized user input
   - Action: Audit attribute formatting logic for all "Info" and "FormattedCustom*" properties

5. **Rich Text Content** (1.1-1.3, 2.1-2.2, 3.1-3.3, 4.1-4.3)
   - Multiple files: News, Blog, Product, Topic views
   - Risk: Admin-generated HTML content with no sanitization
   - Action: Implement server-side HTML sanitization using library like HtmlSanitizer
   - Scope: All rich text editor outputs (Short, Full, Body, Description properties)

### MEDIUM (Address in Next Sprint)
6. **Product Specifications ValueRaw** (3.7, 3.8)
   - Files: _ProductSpecifications.cshtml, CompareProducts.cshtml
   - Risk: Unclear if ValueRaw contains HTML or plain text
   - Action: Investigate data source - if plain text, remove Html.Raw()

7. **Dynamic JavaScript** (3.9, 9.7)
   - Files: _ProductAttributes.cshtml (line 461), PrivateMessages/Index.cshtml (line 22)
   - Risk: Dynamic script injection
   - Action: Review attributeChangeScriptsBuilder and selectSentTab construction

8. **External Content** (16.2)
   - File: Admin NopCommerceNews.cshtml
   - Risk: External RSS feed content
   - Action: Implement HTML sanitization for external content

### LOW (Cleanup/Refactoring)
9. **Unnecessary Html.Raw()** (10.*, 12.*)
   - Conditional HTML attributes (Checkout/CheckoutProgress.cshtml, _ProductAttributes.cshtml)
   - Admin grid URLs (multiple admin views)
   - Action: Remove Html.Raw() - ASP.NET Core handles these natively

10. **Safe Helpers** (11.*)
    - Captcha, Honeypot helpers
    - Action: No change needed - already safe

11. **JavaScript String Encoding** (9.4-9.6)
    - Already using JavaScriptStringEncode
    - Action: Optional - modernize to JSON serialization for consistency

---

## REMEDIATION APPROACH

### Phase 1: Infrastructure (Week 1)
1. **Add HTML Sanitization Library**
   - NuGet: `HtmlSanitizer` or `Ganss.XSS`
   - Configure allowed tags/attributes for rich text content
   - Create sanitization service/helper

2. **Audit FormatText() Implementation**
   - Location: `Nop.Core.Html.HtmlHelper.FormatText()`
   - Ensure: HTML escape → line break conversion → return
   - Fix if necessary

3. **Audit Attribute Formatting Logic**
   - Review: FormattedCustomAddressAttributes generation
   - Review: AttributeInfo, RentalInfo, RecurringInfo generation
   - Review: CheckoutAttributeInfo generation
   - Ensure proper encoding of user input

### Phase 2: Content Sanitization (Week 2)
4. **Implement Server-Side Sanitization**
   - Target: News, Blog, Product, Topic factories/services
   - Properties: Short, Full, Body, ShortDescription, FullDescription, Description
   - Apply: HTML sanitization before model binding

5. **Fix User-Generated Content**
   - FormatText() fixes (if needed)
   - Private messages: Sanitize or plain-text only
   - Return request comments: Verify FormatText() safety

### Phase 3: Modernization (Week 3)
6. **Replace Manual JavaScript Construction**
   - Notifications: Use JSON serialization
   - Alert messages: Use JSON serialization
   - File extensions: Use JSON serialization
   - Review dynamic scripts

7. **Remove Unnecessary Html.Raw()**
   - Conditional attributes: Let Razor handle
   - Admin URLs: Remove wrapper
   - Refactor string.Format with HTML to Razor syntax

### Phase 4: Verification (Week 4)
8. **Security Testing**
   - Test XSS in all rich text fields
   - Test XSS in user comments
   - Test XSS in private messages
   - Test XSS in custom attributes
   - Verify sanitization preserves legitimate HTML

9. **Documentation**
   - Update developer guidelines
   - Document sanitization approach
   - Document safe vs unsafe Html.Raw() usage

---

## ASP.NET CORE MIGRATION NOTES

### Built-in XSS Protection
- ASP.NET Core Razor automatically HTML-encodes output by default
- `@Model.Property` is automatically encoded
- `@Html.Raw()` bypasses encoding - use sparingly

### Replacements
| MVC 5 | ASP.NET Core |
|-------|--------------|
| `@Html.Raw(HttpUtility.JavaScriptStringEncode(text))` | `@Json.Serialize(text)` or `@Html.Raw(Json.Serialize(text))` |
| `@Html.Raw(Url.Action(...))` | `@Url.Action(...)` (no Html.Raw needed) |
| `<tag @(condition ? Html.Raw("attr=\"value\"") : null)>` | `<tag attr='@(condition ? "value" : "")'>` (Razor handles it) |
| Manual JSON arrays | `@Json.Serialize(array)` |

### Conditional Attributes
```csharp
// MVC 5 (old)
<li @(isActive ? @Html.Raw("class=\"active\"") : null)>

// ASP.NET Core (new) - automatic
<li class='@(isActive ? "active" : "")'>

// Or using TagHelper
<li asp-active="@isActive">
```

### JSON Serialization
```csharp
// MVC 5 (old)
var msg = [@Html.Raw("'" + string.Join("', '", messages.Select(x => HttpUtility.JavaScriptStringEncode(x))) + "'")];

// ASP.NET Core (new)
var msg = @Json.Serialize(messages);
```

---

## TESTING CHECKLIST

- [ ] Test XSS payloads in news short/full descriptions
- [ ] Test XSS payloads in blog posts and comments
- [ ] Test XSS payloads in product descriptions (short/full)
- [ ] Test XSS payloads in product attribute descriptions
- [ ] Test XSS payloads in topic/CMS pages
- [ ] Test XSS payloads in category/manufacturer/vendor descriptions
- [ ] Test XSS payloads in private messages
- [ ] Test XSS payloads in order notes
- [ ] Test XSS payloads in custom address attributes
- [ ] Test XSS payloads in checkout attributes
- [ ] Test XSS payloads in return request comments
- [ ] Verify legitimate HTML is preserved (bold, italic, links, lists)
- [ ] Verify JavaScript notifications work correctly
- [ ] Verify admin grids load correctly
- [ ] Verify captcha displays correctly
- [ ] Verify conditional attributes render correctly
- [ ] Test on Chrome, Firefox, Safari, Edge

---

## COMMON XSS TEST PAYLOADS

```html
<script>alert('XSS')</script>
<img src=x onerror=alert('XSS')>
<svg onload=alert('XSS')>
<iframe src="javascript:alert('XSS')">
<input onfocus=alert('XSS') autofocus>
<select onfocus=alert('XSS') autofocus>
<textarea onfocus=alert('XSS') autofocus>
<body onload=alert('XSS')>
<link rel="stylesheet" href="javascript:alert('XSS')">
<object data="javascript:alert('XSS')">
```

---

## RECOMMENDED LIBRARIES

### HTML Sanitization
- **HtmlSanitizer (Ganss.XSS)**: https://github.com/mganss/HtmlSanitizer
  - NuGet: `HtmlSanitizer`
  - MIT License
  - Actively maintained
  - Configurable whitelist approach
  - .NET Standard 2.0+

### Usage Example
```csharp
using Ganss.XSS;

var sanitizer = new HtmlSanitizer();

// Configure allowed tags and attributes
sanitizer.AllowedTags.Clear();
sanitizer.AllowedTags.Add("p");
sanitizer.AllowedTags.Add("br");
sanitizer.AllowedTags.Add("strong");
sanitizer.AllowedTags.Add("em");
sanitizer.AllowedTags.Add("u");
sanitizer.AllowedTags.Add("a");
sanitizer.AllowedTags.Add("ul");
sanitizer.AllowedTags.Add("ol");
sanitizer.AllowedTags.Add("li");
sanitizer.AllowedTags.Add("h1");
sanitizer.AllowedTags.Add("h2");
sanitizer.AllowedTags.Add("h3");

sanitizer.AllowedAttributes.Add("href");
sanitizer.AllowedAttributes.Add("title");
sanitizer.AllowedAttributes.Add("target");

// Sanitize content
var clean = sanitizer.Sanitize(dirtyHtml);
```

---

## CONCLUSION

This inventory documents **89+ instances** of `@Html.Raw()` usage across the nopCommerce 3.90 codebase. 

**Key Findings:**
- **~30 instances** of rich text content requiring HTML sanitization
- **~15 instances** of formatted attributes requiring investigation
- **~8 instances** of JavaScript/JSON output requiring modernization
- **~18 instances** of unnecessary Html.Raw() that can be removed in ASP.NET Core
- **~7 instances** of trusted helpers requiring no action
- **~10+ instances** in admin views (low priority)

**Critical Actions:**
1. Implement HTML sanitization for all rich text editor content
2. Audit FormatText() and attribute formatting logic
3. Review private messages for XSS vulnerability
4. Modernize JavaScript/JSON output using JSON serialization
5. Remove unnecessary Html.Raw() during ASP.NET Core migration

This inventory provides the foundation for systematic XSS remediation during the ASP.NET Core 9 migration.

---

## TASK 5 COMPLETION STATUS - CMS/Topic and Miscellaneous Remediation

**Completed:** MEDIUM and LOW priority @Html.Raw() instances addressed

### Items Fixed in Task 5:

1. **Topic/CMS Content (Section 4) - COMPLETED**
   - Status: All topic views (TopicDetails.cshtml, TopicBlock.cshtml) already using `Model.SanitizedBody`
   - TopicModelFactory has complete sanitization implementation
   - No changes required - already addressed in previous tasks

2. **Catalog Descriptions (Section 5) - COMPLETED**
   - Added `SanitizedDescription` property to CategoryModel and VendorModel
   - ManufacturerModel already had sanitization from previous task
   - Updated CatalogModelFactory to populate SanitizedDescription for all catalog entities
   - Updated views to use sanitized properties:
     * CategoryTemplate.ProductsInGridOrLines.cshtml → `Model.SanitizedDescription`
     * Vendor.cshtml → `Model.SanitizedDescription`
     * ManufacturerTemplate (already using SanitizedDescription)
   - Subcategory descriptions also sanitized in factory

3. **Product Attribute Descriptions (Section 3.4) - ALREADY COMPLETED**
   - ProductDetailsModel.ProductAttributeModel already has `SanitizedDescription` property
   - _ProductAttributes.cshtml already using `attribute.SanitizedDescription`
   - Addressed in previous HIGH priority tasks

4. **Product Specifications ValueRaw (Section 3.7, 3.8) - COMPLETED**
   - Fixed title attribute usage in _ProductSpecifications.cshtml (line 49)
   - Fixed title attribute usage in CompareProducts.cshtml (line 157)
   - Changed from `value.ValueRaw` to `value.SanitizedValueRaw`
   - Main specification values already using sanitized version

5. **Address FormattedCustomAddressAttributes (Section 7) - ALREADY SAFE**
   - Views no longer use @Html.Raw()
   - ASP.NET Core auto-encodes by default
   - Order/Details.cshtml and _OrderReviewData.cshtml output directly (HTML-encoded)
   - No remediation needed

6. **UserAgreement & DownloadableProducts (Section 15) - ALREADY SAFE**
   - UserAgreement.cshtml does NOT use @Html.Raw() (line 28 outputs directly)
   - DownloadableProducts.cshtml does NOT use @Html.Raw() (line 66 outputs directly)
   - Factories already sanitize content as defensive measure
   - Added SanitizedUserAgreementText and SanitizedProductAttributes properties for consistency

7. **Shipping Method Descriptions (Section 8) - ALREADY SAFE**
   - All shipping description views use `Nop.Core.Html.HtmlHelper.FormatText()`
   - FormatText properly escapes HTML before adding line breaks
   - No XSS risk - function designed to prevent HTML injection
   - Files: ShippingMethod.cshtml, OpcShippingMethods.cshtml

8. **Admin NopCommerce RSS Feed (Section 16.2) - COMPLETED**
   - Added `SanitizedSummary` property to NopCommerceNewsDetailsModel  
   - Updated HomeModelFactory to sanitize external RSS feed content
   - Updated admin view (NopCommerceNews/Default.cshtml) to use `item.SanitizedSummary`
   - Protects against XSS from external content sources

### Items NOT in Scope for Task 5:
- HIGH priority items (News, Blog, Product content) - handled in previous tasks (Tasks 2-4)
- CRITICAL JavaScript/JSON output (Section 9) - scheduled for Task 6
- Conditional HTML attributes (Section 10) - will be cleaned up in Task 6
- Order/Cart Attributes (Section 6) - handled in previous HIGH priority task

### Summary:
- All MEDIUM/LOW priority @Html.Raw() instances reviewed
- 4 categories required code changes (Catalog descriptions, Specs, RSS feed)
- 4 categories already safe (Address, UserAgreement, Downloads, Shipping)  
- Consistent sanitization approach applied across application
- No breaking changes to functionality

---

**Next Steps:** Proceed to Task #6 (Fix JavaScript injection patterns and JSON serialization) to address remaining CRITICAL priority items.
