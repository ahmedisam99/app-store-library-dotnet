using System;

namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// Error codes that App Store Server API responses return.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/error-codes"/>
public enum APIError
{
    /// <summary>
    /// An error that indicates an invalid request.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/generalbadrequesterror"/>
    GeneralBadRequest = 4000000,

    /// <summary>
    /// An error that indicates an invalid app identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidappidentifiererror"/>
    InvalidAppIdentifier = 4000002,

    /// <summary>
    /// An error that indicates the request limit is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidlimiterror"/>
    InvalidLimit = 4000004,

    /// <summary>
    /// An error that indicates an invalid request revision.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidrequestrevisionerror"/>
    InvalidRequestRevision = 4000005,

    /// <summary>
    /// An error that indicates an invalid transaction identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidtransactioniderror"/>
    InvalidTransactionId = 4000006,

    /// <summary>
    /// An error that indicates an invalid original transaction identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidoriginaltransactioniderror"/>
    InvalidOriginalTransactionId = 4000008,

    /// <summary>
    /// An error that indicates an invalid extend-by-days value.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidextendbydayserror"/>
    InvalidExtendByDays = 4000009,

    /// <summary>
    /// An error that indicates an invalid reason code.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidextendreasoncodeerror"/>
    InvalidExtendReasonCode = 4000010,

    /// <summary>
    /// An error that indicates an invalid request identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidrequestidentifiererror"/>
    InvalidRequestIdentifier = 4000011,

    /// <summary>
    /// An error that indicates that the start date is earlier than the earliest allowed date.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/startdatetoofarinpasterror"/>
    StartDateTooFarInPast = 4000012,

    /// <summary>
    /// An error that indicates that the end date precedes the start date, or the two dates are equal.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/startdateafterenddateerror"/>
    StartDateAfterEndDate = 4000013,

    /// <summary>
    /// An error that indicates the pagination token is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidpaginationtokenerror"/>
    InvalidPaginationToken = 4000014,

    /// <summary>
    /// An error that indicates the start date is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidstartdateerror"/>
    InvalidStartDate = 4000015,

    /// <summary>
    /// An error that indicates the end date is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidenddateerror"/>
    InvalidEndDate = 4000016,

    /// <summary>
    /// An error that indicates the pagination token expired.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/paginationtokenexpirederror"/>
    PaginationTokenExpired = 4000017,

    /// <summary>
    /// An error that indicates the notification type or subtype is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidnotificationtypeerror"/>
    InvalidNotificationType = 4000018,

    /// <summary>
    /// An error that indicates the request is invalid because it has too many constraints applied.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/multiplefilterssuppliederror"/>
    MultipleFiltersSupplied = 4000019,

    /// <summary>
    /// An error that indicates the test notification token is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidtestnotificationtokenerror"/>
    InvalidTestNotificationToken = 4000020,

    /// <summary>
    /// An error that indicates an invalid sort parameter.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidsorterror"/>
    InvalidSort = 4000021,

    /// <summary>
    /// An error that indicates an invalid product type parameter.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidproducttypeerror"/>
    InvalidProductType = 4000022,

    /// <summary>
    /// An error that indicates the product ID parameter is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidproductiderror"/>
    InvalidProductId = 4000023,

    /// <summary>
    /// An error that indicates an invalid subscription group identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidsubscriptiongroupidentifiererror"/>
    InvalidSubscriptionGroupIdentifier = 4000024,

    /// <summary>
    /// An error that indicates the query parameter exclude-revoked is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidexcluderevokederror"/>
    [Obsolete]
    InvalidExcludeRevoked = 4000025,

    /// <summary>
    /// An error that indicates an invalid in-app ownership type parameter.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidinappownershiptypeerror"/>
    InvalidInAppOwnershipType = 4000026,

    /// <summary>
    /// An error that indicates a required storefront country code is empty.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidemptystorefrontcountrycodelisterror"/>
    InvalidEmptyStorefrontCountryCodeList = 4000027,

    /// <summary>
    /// An error that indicates a storefront code is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidstorefrontcountrycodeerror"/>
    InvalidStorefrontCountryCode = 4000028,

    /// <summary>
    /// An error that indicates the revoked parameter contains an invalid value.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidrevokederror"/>
    InvalidRevoked = 4000030,

    /// <summary>
    /// An error that indicates the status parameter is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidstatuserror"/>
    InvalidStatus = 4000031,

    /// <summary>
    /// An error that indicates the value of the account tenure field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidaccounttenureerror"/>
    InvalidAccountTenure = 4000032,

    /// <summary>
    /// An error that indicates the value of the app account token field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidappaccounttokenerror"/>
    InvalidAppAccountToken = 4000033,

    /// <summary>
    /// An error that indicates the value of the consumption status field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidconsumptionstatuserror"/>
    InvalidConsumptionStatus = 4000034,

    /// <summary>
    /// An error that indicates the customer consented field is invalid or doesn't indicate that the customer consented.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidcustomerconsentederror"/>
    InvalidCustomerConsented = 4000035,

    /// <summary>
    /// An error that indicates the value in the delivery status field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invaliddeliverystatuserror"/>
    InvalidDeliveryStatus = 4000036,

    /// <summary>
    /// An error that indicates the value in the lifetime dollars purchased field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidlifetimedollarspurchasederror"/>
    InvalidLifetimeDollarsPurchased = 4000037,

    /// <summary>
    /// An error that indicates the value in the lifetime dollars refunded field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidlifetimedollarsrefundederror"/>
    InvalidLifetimeDollarsRefunded = 4000038,

    /// <summary>
    /// An error that indicates the value in the platform field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidplatformerror"/>
    InvalidPlatform = 4000039,

    /// <summary>
    /// An error that indicates the value in the playtime field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidplaytimeerror"/>
    InvalidPlayTime = 4000040,

    /// <summary>
    /// An error that indicates the value in the sample content provided field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidsamplecontentprovidederror"/>
    InvalidSampleContentProvided = 4000041,

    /// <summary>
    /// An error that indicates the value in the user status field is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invaliduserstatuserror"/>
    InvalidUserStatus = 4000042,

    /// <summary>
    /// An error that indicates the transaction identifier doesn't represent a consumable in-app purchase.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidtransactionnotconsumableerror"/>
    [Obsolete]
    InvalidTransactionNotConsumable = 4000043,

    /// <summary>
    /// An error that indicates an invalid refund preference value.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidrefundpreferenceerror"/>
    InvalidRefundPreference = 4000044,

    /// <summary>
    /// An error that indicates the transaction identifier represents an unsupported in-app purchase type.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidtransactiontypenotsupportederror"/>
    InvalidTransactionTypeNotSupported = 4000047,

    /// <summary>
    /// An error that indicates the endpoint doesn't support an app transaction ID.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/apptransactionidnotsupportederror"/>
    AppTransactionIdNotSupported = 4000048,

    /// <summary>
    /// The currency value is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidcurrencyerror"/>
    InvalidCurrency = 4000053,

    /// <summary>
    /// At least one type of change must be provided in a modify subscription request.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/oneitemneededinmodifyerror"/>
    OneItemNeededInModify = 4000063,

    /// <summary>
    /// The required field, requestInfo, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrequestinfoerror"/>
    NullRequestInfo = 4000079,

    /// <summary>
    /// The required field, requestReferenceId, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrequestreferenceiderror"/>
    NullRequestReferenceId = 4000080,

    /// <summary>
    /// The requestReferenceId value is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrequestreferenceiderror"/>
    InvalidRequestReferenceId = 4000081,

    /// <summary>
    /// The consistencyToken value is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidconsistencytokenerror"/>
    InvalidConsistencyToken = 4000082,

    /// <summary>
    /// The required field, version, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullversionerror"/>
    NullVersion = 4000083,

    /// <summary>
    /// The value of version is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/unexpectedversionerror"/>
    UnexpectedVersion = 4000084,

    /// <summary>
    /// The required field, transactionId, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulltransactioniderror"/>
    NullTransactionId = 4000085,

    /// <summary>
    /// The price field must contain a positive number.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/negativepriceerror"/>
    NegativePrice = 4000086,

    /// <summary>
    /// Exceeds the maximum length of the SKU field.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/skulengthexceedederror"/>
    SkuLengthExceeded = 4000087,

    /// <summary>
    /// Exceeds the maximum length of the description field.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/descriptionlengthexceedederror"/>
    DescriptionLengthExceeded = 4000088,

    /// <summary>
    /// Exceeds the maximum length of the displayName field.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/displaynamelengthexceedederror"/>
    DisplayNameLengthExceeded = 4000089,

    /// <summary>
    /// The proratedPrice field must contain a positive number.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/negativeproratedpriceerror"/>
    NegativeProratedPrice = 4000091,

    /// <summary>
    /// The required field, offer period, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullofferperioderror"/>
    NullOfferPeriod = 4000092,

    /// <summary>
    /// The required field, periodCount, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullperiodcounterror"/>
    NullPeriodCount = 4000093,

    /// <summary>
    /// Period count must be a positive number.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/periodcountnotpositiveerror"/>
    PeriodCountNotPositive = 4000094,

    /// <summary>
    /// The required field, reason, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullreasonerror"/>
    NullReason = 4000095,

    /// <summary>
    /// Previous original transaction id is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidprevioustransactioniderror"/>
    InvalidPreviousTransactionId = 4000096,

    /// <summary>
    /// The requestReferenceId was repeated.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/repeatedrequestreferenceiderror"/>
    RepeatedRequestReferenceId = 4000097,

    /// <summary>
    /// The required field, currency, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullcurrencyerror"/>
    NullCurrency = 4000098,

    /// <summary>
    /// The required field, taxCode, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulltaxcodeerror"/>
    NullTaxCode = 4000099,

    /// <summary>
    /// The required field, storefront, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullstorefronterror"/>
    NullStorefront = 4000100,

    /// <summary>
    /// The required field, items, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullitemserror"/>
    NullItems = 4000101,

    /// <summary>
    /// The required field, item, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullitemerror"/>
    NullItem = 4000102,

    /// <summary>
    /// The required field, descriptors, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulldescriptorserror"/>
    NullDescriptors = 4000103,

    /// <summary>
    /// The required field, period, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullperioderror"/>
    NullPeriod = 4000104,

    /// <summary>
    /// The required field, SKU, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullskuerror"/>
    NullSku = 4000105,

    /// <summary>
    /// The required field, displayName, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulldisplaynameerror"/>
    NullDisplayName = 4000106,

    /// <summary>
    /// The required field, description, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulldescriptionerror"/>
    NullDescription = 4000107,

    /// <summary>
    /// The required field, price, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullpriceerror"/>
    NullPrice = 4000109,

    /// <summary>
    /// The required field, retainBillingCycle, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullretainbillingcycleerror"/>
    NullRetainBillingCycle = 4000110,

    /// <summary>
    /// The required field, effective, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulleffectiveerror"/>
    NullEffective = 4000111,

    /// <summary>
    /// The required field, SKU in changeItems, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullnewskuerror"/>
    NullNewSku = 4000112,

    /// <summary>
    /// The previous subscription targeted is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidprevioussubscriptionerror"/>
    InvalidPreviousSubscription = 4000113,

    /// <summary>
    /// Provided SKU is already owned.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/productalreadyexistserror"/>
    ProductAlreadyExists = 4000114,

    /// <summary>
    /// Product changes are invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidproductchangeserror"/>
    InvalidProductChanges = 4000115,

    /// <summary>
    /// The targeted salable isn't configured as a generic salable.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidsalableerror"/>
    InvalidSalable = 4000116,

    /// <summary>
    /// The salable duration is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidsalabledurationerror"/>
    InvalidSalableDuration = 4000117,

    /// <summary>
    /// The displayName is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invaliddisplaynameerror"/>
    InvalidDisplayName = 4000118,

    /// <summary>
    /// The description is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invaliddescriptionerror"/>
    InvalidDescription = 4000119,

    /// <summary>
    /// The requested product to change doesn't exist.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidproducterror"/>
    InvalidProduct = 4000121,

    /// <summary>
    /// The SKU was invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidskuerror"/>
    InvalidSku = 4000122,

    /// <summary>
    /// The refundType is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrefundtypeerror"/>
    InvalidRefundType = 4000123,

    /// <summary>
    /// The refundReason is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrefundreasonerror"/>
    InvalidRefundReason = 4000124,

    /// <summary>
    /// The change reason is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidchangereasonerror"/>
    InvalidChangeReason = 4000125,

    /// <summary>
    /// The offer reason is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidofferreasonerror"/>
    InvalidOfferReason = 4000126,

    /// <summary>
    /// The taxCode is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidtaxproductcodeerror"/>
    InvalidTaxProductCode = 4000127,

    /// <summary>
    /// The offer period is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidofferperioderror"/>
    InvalidOfferPeriod = 4000128,

    /// <summary>
    /// The offer periodCount is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidofferperiodcounterror"/>
    InvalidOfferPeriodCount = 4000129,

    /// <summary>
    /// The renewal period is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrenewalperioderror"/>
    InvalidRenewalPeriod = 4000130,

    /// <summary>
    /// The renewal price is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrenewalpriceerror"/>
    InvalidRenewalPrice = 4000131,

    /// <summary>
    /// The amount is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidamounterror"/>
    InvalidAmount = 4000132,

    /// <summary>
    /// The storefronts mismatch.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/mismatchedstorefronterror"/>
    MismatchedStorefront = 4000133,

    /// <summary>
    /// Pricing isn't configured for the storefront.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/missingpricingconfigforstorefronterror"/>
    MissingPricingConfigForStorefront = 4000134,

    /// <summary>
    /// The operation isn't allowed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/operationnotallowederror"/>
    OperationNotAllowed = 4000135,

    /// <summary>
    /// More items were provided than allowed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/moreitemsthanallowederror"/>
    MoreItemsThanAllowed = 4000136,

    /// <summary>
    /// More offers were provided than allowed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/moreoffersthanallowederror"/>
    MoreOffersThanAllowed = 4000137,

    /// <summary>
    /// The addItems and changeItems entries cannot be empty.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/emptyaddchangeitemserror"/>
    EmptyAddChangeItems = 4000139,

    /// <summary>
    /// All items must be updated on a period change.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/missingupdateditemswithperiodchangeerror"/>
    MissingUpdatedItemsWithPeriodChange = 4000140,

    /// <summary>
    /// Period reset conflicts with retaining billing cycle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/periodresetwithretainbillingcycleerror"/>
    PeriodResetWithRetainBillingCycle = 4000141,

    /// <summary>
    /// A period change at next cycle conflicts with addition at the current period.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/periodchangeeffectiveconflicterror"/>
    PeriodChangeEffectiveConflict = 4000142,

    /// <summary>
    /// Multiple operations on a single SKU isn't allowed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/multipleoperationsonsingleskuerror"/>
    MultipleOperationsOnSingleSku = 4000143,

    /// <summary>
    /// The removeItems object was present without addItems or changeItems.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/removeitemswithoutaddorchangeitemserror"/>
    RemoveItemsWithoutAddOrChangeItems = 4000144,

    /// <summary>
    /// A product in removeItems wasn't found for the given subscription.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/removeitemnotfounderror"/>
    RemoveItemNotFound = 4000145,

    /// <summary>
    /// The targeted item in changeItems wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/changeitemnotfounderror"/>
    ChangeItemNotFound = 4000146,

    /// <summary>
    /// The request contains a billing period that doesn't align with the subscription's billing cycle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/misalignedbillingcycleerror"/>
    MisalignedBillingCycle = 4000147,

    /// <summary>
    /// Bill cycle reset with effective later.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/billingcycleresetwitheffectivelatererror"/>
    BillingCycleResetWithEffectiveLater = 4000148,

    /// <summary>
    /// Period change immediately with effective later.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/periodchangeimmediatewitheffectiveatnextbillingcycleerror"/>
    PeriodChangeImmediateWithEffectiveAtNextBillingCycle = 4000149,

    /// <summary>
    /// Prorated price and offer price are mutually exclusive.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/multiplepriceserror"/>
    MultiplePrices = 4000150,

    /// <summary>
    /// The prorated price was invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidproratedpriceerror"/>
    InvalidProratedPrice = 4000151,

    /// <summary>
    /// The subscription offer price is higher than the regular subscription price.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidofferpriceerror"/>
    InvalidOfferPrice = 4000152,

    /// <summary>
    /// The refundAmount value is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrefundamounterror"/>
    NullRefundAmount = 4000153,

    /// <summary>
    /// The refundAmount must be a positive number.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/negativerefundamounterror"/>
    NegativeRefundAmount = 4000154,

    /// <summary>
    /// Can't provide the refund amount because the refundType isn't CUSTOM.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/refundamountwithoutcustomerror"/>
    RefundAmountWithoutCustom = 4000155,

    /// <summary>
    /// The required field, refundReason, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrefundreasonerror"/>
    NullRefundReason = 4000156,

    /// <summary>
    /// The required field, refundType, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrefundtypeerror"/>
    NullRefundType = 4000157,

    /// <summary>
    /// The type SIMULATE_REFUND_DECLINE is only valid in Sandbox.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/simulaterefunddeclineonlyinsandboxerror"/>
    SimulateRefundDeclineOnlyInSandbox = 4000158,

    /// <summary>
    /// The required field, refundRiskingPreference, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullrefundriskingerror"/>
    NullRefundRisking = 4000159,

    /// <summary>
    /// When included, provide at least one item in items.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/atleastoneitemerror"/>
    AtLeastOneItem = 4000160,

    /// <summary>
    /// An error that indicates the image that's uploading is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/invalidimageerror"/>
    InvalidImage = 4000161,

    /// <summary>
    /// An error that indicates the header text is too long.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/headertoolongerror"/>
    HeaderTooLong = 4000162,

    /// <summary>
    /// An error that indicates the body text is too long.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/bodytoolongerror"/>
    BodyTooLong = 4000163,

    /// <summary>
    /// An error that indicates the locale is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/invalidlocaleerror"/>
    InvalidLocale = 4000164,

    /// <summary>
    /// Provide either the displayName or a description.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/atleastoneofdisplaynameordescriptionerror"/>
    AtLeastOneOfDisplayNameOrDescription = 4000165,

    /// <summary>
    /// The required field, targetProductID, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulltargetproductiderror"/>
    NullTargetProductId = 4000166,

    /// <summary>
    /// The targetProductID value is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidtargetproductiderror"/>
    InvalidTargetProductId = 4000167,

    /// <summary>
    /// The active subscription must contain at least one item and cannot be completely empty.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/removalallnotallowederror"/>
    RemovalAllNotAllowed = 4000168,

    /// <summary>
    /// The required field, currentSKU, is missing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullcurrentskuerror"/>
    NullCurrentSku = 4000169,

    /// <summary>
    /// Exceeds the maximum length of the currentSKU field.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/currentskulengthexceedederror"/>
    CurrentSkuLengthExceeded = 4000170,

    /// <summary>
    /// The required field, advancedCommerceData, was null.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nulladvancedcommercedataerror"/>
    NullAdvancedCommerceData = 4000171,

    /// <summary>
    /// The operation is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidoperationerror"/>
    InvalidOperation = 4000172,

    /// <summary>
    /// The payload is malformed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/malformedpayloaderror"/>
    MalformedPayload = 4000173,

    /// <summary>
    /// The signature is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidsignatureerror"/>
    InvalidSignature = 4000174,

    /// <summary>
    /// An error that indicates the alternative text for an image is too long.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/alttexttoolongerror"/>
    AltTextTooLong = 4000175,

    /// <summary>
    /// The subscription was already migrated.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionalreadymigratederror"/>
    SubscriptionAlreadyMigrated = 4000176,

    /// <summary>
    /// An active or pending offer prevents changes to the item mid-cycle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/offerpreventsitemmidcyclechangeerror"/>
    OfferPreventsItemMidCycleChange = 4000177,

    /// <summary>
    /// Price change is not allowed through plan modification.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/pricechangenotsupportedthroughmodifyitemserror"/>
    PriceChangeNotSupportedThroughModifyItems = 4000178,

    /// <summary>
    /// The number of items in subscription exceeds the limit.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/itemlimitexceedederror"/>
    ItemLimitExceeded = 4000179,

    /// <summary>
    /// Pending subscription changes must specify a renewalItem, and if there are no pending changes, a renewalItem cannot be specified.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/pendingchangesmismatcherror"/>
    PendingChangesMismatch = 4000180,

    /// <summary>
    /// The transaction has pending refunds.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/pendingrefunderror"/>
    PendingRefund = 4000181,

    /// <summary>
    /// Only requests against the latest transaction can have a PRORATED refundType value.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/proratedonlylatesttransactionerror"/>
    ProratedOnlyLatestTransaction = 4000182,

    /// <summary>
    /// An error that indicates the app account token value is not a valid UUID.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidappaccounttokenuuiderror"/>
    InvalidAppAccountTokenUuid = 4000183,

    /// <summary>
    /// If one item has a refundReason value of SIMULATE_REFUND_DECLINE, all items must have a refundReason value of SIMULATE_REFUND_DECLINE.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/partialsimulaterefunddeclineerror"/>
    PartialSimulateRefundDecline = 4000184,

    /// <summary>
    /// An error that indicates the transaction is for a product the customer obtains through Family Sharing, which the endpoint doesn't support.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/familytransactionnotsupportederror"/>
    FamilyTransactionNotSupported = 4000185,

    /// <summary>
    /// Only active subscriptions are revocable.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/revokeoninactivesubscriptionerror"/>
    RevokeOnInactiveSubscription = 4000186,

    /// <summary>
    /// An error that indicates the endpoint expects an original transaction identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/transactionidisnotoriginaltransactioniderror"/>
    TransactionIdIsNotOriginalTransactionId = 4000187,

    /// <summary>
    /// quantity can't be more than one.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidquantityerror"/>
    InvalidQuantity = 4000191,

    /// <summary>
    /// dependentSKUs can't be shared between multiple SKUs.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/dependentskuscannotbesharederror"/>
    DependentSkusCannotBeShared = 4000192,

    /// <summary>
    /// dependentSKUs can't be chained.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/dependentskuscannotbechainederror"/>
    DependentSkusCannotBeChained = 4000193,

    /// <summary>
    /// The same SKU can't be repeated in this request.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/itemcannotbespecifiedmultipletimeserror"/>
    ItemCannotBeSpecifiedMultipleTimes = 4000194,

    /// <summary>
    /// A price change can't be issued when the price increase has already been communicated.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/pricechangecannotbeissuedwhenalreadycommunicatederror"/>
    PriceChangeCannotBeIssuedWhenAlreadyCommunicated = 4000205,

    /// <summary>
    /// An error that indicates the consumption percentage is outside the valid range.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/consumptionpercentageoutofrangeerror"/>
    ConsumptionPercentageOutOfRange = 4000207,

    /// <summary>
    /// An error that indicates the consumption percentage must be zero for the provided delivery status.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/undeliveredconsumptionpercentagenonzeroerror"/>
    UndeliveredConsumptionPercentageNonZero = 4000208,

    /// <summary>
    /// An error that indicates the consumption percentage field is unsupported for auto-renewable subscription transactions.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/consumptionpercentageautorenewablesubscriptionerror"/>
    ConsumptionPercentageAutoRenewableSubscription = 4000209,

    /// <summary>
    /// An error that indicates Advanced Commerce API transactions are not supported by the endpoint.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/advancedcommercetransactionnotsupportederror"/>
    AdvancedCommerceTransactionNotSupported = 4000210,

    /// <summary>
    /// An error the API returns that indicates the performance test request is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/invalidperformancetestrequesterror"/>
    InvalidPerformanceTestRequest = 4000211,

    /// <summary>
    /// An error that indicates the request ID is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/invalidrequestiderror"/>
    InvalidRequestId = 4000212,

    /// <summary>
    /// An error that indicates an error with an existing test.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/existingperformancetestrunerror"/>
    ExistingPerformanceTestRun = 4000213,

    /// <summary>
    /// Price provided for a changed item with an offer while subject to a price increase was invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidpriceforchangeiteminpriceincreaseerror"/>
    InvalidPriceForChangeItemInPriceIncrease = 4000214,

    /// <summary>
    /// An error that indicates the URL is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequestrealtimeurlerror"/>
    BadRequestRealtimeUrl = 4000215,

    /// <summary>
    /// An error that indicates the image size provided is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequestimagesizeerror"/>
    BadRequestImageSize = 4000216,

    /// <summary>
    /// An error that indicates there are too many bullet points.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequesttoomanybulletpointserror"/>
    BadRequestTooManyBulletPoints = 4000218,

    /// <summary>
    /// An error that indicates the text for a bullet point is too long.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequestbulletpointtexttoolongerror"/>
    BadRequestBulletPointTextTooLong = 4000219,

    /// <summary>
    /// SKU values provided in request must be a SKU that will renew.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidskuprovidedmustbecurrentskusettorenewerror"/>
    InvalidSkuProvidedMustBeCurrentSkuSetToRenew = 4000220,

    /// <summary>
    /// Advanced Commerce API Price Increase mechanism is not currently supported in India.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/acapriceincreaseisnotcurrentlysupportedinindiaerror"/>
    AcaPriceIncreaseIsNotCurrentlySupportedInIndia = 4000221,

    /// <summary>
    /// A prorated price shouldn't be present to change items with the change taking effect later.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidproratedpriceforchangeitemwitheffectivelatererror"/>
    InvalidProratedPriceForChangeItemWithEffectiveLater = 4000222,

    /// <summary>
    /// The subscription offer configuration is invalid; free trial offers must use a period count of 1.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/freetrialoffermustuseperiodcountofoneerror"/>
    FreeTrialOfferMustUsePeriodCountOfOne = 4000223,

    /// <summary>
    /// An error that indicates that no image object is included, but the request indicates that the header should be placed above the image.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequestaboveimagerequiresanimageerror"/>
    BadRequestAboveImageRequiresAnImage = 4000224,

    /// <summary>
    /// An error that indicates the group identifier is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidgroupiderror"/>
    InvalidGroupId = 4000225,

    /// <summary>
    /// An error that indicates the transaction is one that an organization or group assigns to the customer, which the endpoint doesn't support.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/invalidassignedtransactionnotsupportederror"/>
    InvalidAssignedTransactionNotSupported = 4000227,

    /// <summary>
    /// Duplicate SKUs aren't allowed in a single request.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/duplicateskuinrequesterror"/>
    DuplicateSkuInRequest = 4000228,

    /// <summary>
    /// A bundleItem's previousTransactionId must not reference a bundle subscription.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemprevioustransactionidisbundleerror"/>
    BundleItemPreviousTransactionIdIsBundle = 4000230,

    /// <summary>
    /// The partner information is invalid. Both id and name are required.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidpartnerinfoerror"/>
    InvalidPartnerInfo = 4000231,

    /// <summary>
    /// leaves[] may only be specified for items that reference a bundle subscription.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemsonnonbundleparenterror"/>
    BundleItemsOnNonBundleParent = 4000232,

    /// <summary>
    /// The transactionId on a change item must match an existing item's transactionId.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidtargettransactioniderror"/>
    InvalidTargetTransactionId = 4000235,

    /// <summary>
    /// Cannot transition between standalone and bundle subscriptions.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/structuralmismatcherror"/>
    StructuralMismatch = 4000236,

    /// <summary>
    /// A bundleItem SKU cannot equal the root subscription's SKU.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/rootbundleitemskucollisionerror"/>
    RootBundleItemSkuCollision = 4000237,

    /// <summary>
    /// The previousTransactionId field is only valid on bundle leaves that are new additions, not on leaves that match an existing leaf SKU.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/previoustransactionidonexistingbundleitemerror"/>
    PreviousTransactionIdOnExistingBundleItem = 4000238,

    /// <summary>
    /// A bundleItem's previousTransactionId cannot reference the subscription being modified.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/selfreferentialprevioustransactioniderror"/>
    SelfReferentialPreviousTransactionId = 4000239,

    /// <summary>
    /// Two or more items or leaves would have the same SKU after the modify (including renames via sku).
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/duplicatepoststateskuerror"/>
    DuplicatePostStateSku = 4000240,

    /// <summary>
    /// An error that indicates the group subscription endpoint doesn't support the transaction identifier of a bundle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/bundletransactionidnotsupportederror"/>
    BundleTransactionIdNotSupported = 4000241,

    /// <summary>
    /// Removing a bundleItem is a downgrade and must be effective at NEXT_BILL_CYCLE; an IMMEDIATELY modify cannot drop existing bundleItems.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemremovalrequiresnextbillcycleerror"/>
    BundleItemRemovalRequiresNextBillCycle = 4000242,

    /// <summary>
    /// Adding a bundleItem is an upgrade and must be effective IMMEDIATELY; a NEXT_BILL_CYCLE modify cannot introduce new bundleItems.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundleitemadditionrequiresimmediatelyerror"/>
    BundleItemAdditionRequiresImmediately = 4000243,

    /// <summary>
    /// An error that indicates a text field in the request is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/badrequestinvalidtextfielderror"/>
    BadRequestInvalidTextField = 4000250,

    /// <summary>
    /// An error that indicates the subscription has no seats available to claim.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/noavailableseatserror"/>
    NoAvailableSeats = 4000251,

    /// <summary>
    /// An error that indicates the request includes too many volume price tiers.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/toomanyseatpricetierserror"/>
    TooManySeatPriceTiers = 4000266,

    /// <summary>
    /// An error that indicates a volume price tier has an invalid maximum seat quantity.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidmaximumseatquantityerror"/>
    InvalidMaximumSeatQuantity = 4000267,

    /// <summary>
    /// An error that indicates the volume price tiers aren't in order of decreasing price.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/seatpricetiersnotdecreasingerror"/>
    SeatPriceTiersNotDecreasing = 4000268,

    /// <summary>
    /// An error that indicates the request includes volume price tiers for a bundle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/seatpricetiersnotallowedforbundleerror"/>
    SeatPriceTiersNotAllowedForBundle = 4000269,

    /// <summary>
    /// An error that indicates the request includes both a price and volume price tiers for an item.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/pricenotallowedwithseatpricetierserror"/>
    PriceNotAllowedWithSeatPriceTiers = 4000270,

    /// <summary>
    /// An error that indicates the transaction isn't for a subscription that uses developer-hosted invitations.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/transactionnotdevmanagedgrouperror"/>
    TransactionNotDevManagedGroup = 4000273,

    /// <summary>
    /// The principalAppAppleId must match the appAppleId of at least one bundleItem.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/principalappnotinbundleerror"/>
    PrincipalAppNotInBundle = 4000274,

    /// <summary>
    /// A bundleItem that sets appAppleId must also set appleProductId.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/appappleidrequiresappleproductiderror"/>
    AppAppleIdRequiresAppleProductId = 4000275,

    /// <summary>
    /// The required field, principalAppAppleId, is missing for a bundle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/nullprincipalappappleiderror"/>
    NullPrincipalAppAppleId = 4000276,

    /// <summary>
    /// An error that indicates the request includes a final quantity or volume price tiers without the other.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/finalquantityandseatpricetiersnotpairederror"/>
    FinalQuantityAndSeatPriceTiersNotPaired = 4000279,

    /// <summary>
    /// An error that indicates the final number of seats is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidfinalquantityerror"/>
    InvalidFinalQuantity = 4000280,

    /// <summary>
    /// An error that indicates the request would reduce the number of seats.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/seatdecreasenotallowederror"/>
    SeatDecreaseNotAllowed = 4000281,

    /// <summary>
    /// An error that indicates a request to add seats includes other changes.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/addseatsmustbesolechangeerror"/>
    AddSeatsMustBeSoleChange = 4000282,

    /// <summary>
    /// An error that indicates a request to add seats doesn't take effect immediately.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/addseatsrequiresimmediateeffectiveerror"/>
    AddSeatsRequiresImmediateEffective = 4000285,

    /// <summary>
    /// An error that indicates the request doesn't include volume price tiers for an item that requires them.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/seatpricetiersrequirederror"/>
    SeatPriceTiersRequired = 4000287,

    /// <summary>
    /// An error that indicates the request combines a custom refund with a revocation for a multiseat purchase.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/customrefundwithrevokenotallowedformultiseatsubscriptionerror"/>
    CustomRefundWithRevokeNotAllowedForMultiSeatSubscription = 4000288,

    /// <summary>
    /// An error that indicates the number of seats to revoke is invalid.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/invalidrevokeseatquantityerror"/>
    InvalidRevokeSeatQuantity = 4000289,

    /// <summary>
    /// An error that indicates the request includes a number of seats to revoke for a subscription that isn't a multiseat purchase.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/revokeseatquantityrequiresmultiseatsubscriptionerror"/>
    RevokeSeatQuantityRequiresMultiSeatSubscription = 4000290,

    /// <summary>
    /// This endpoint requires a bundle transaction id.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/transactionidmustbebundleerror"/>
    TransactionIdMustBeBundle = 4000292,

    /// <summary>
    /// A displayName or description change that keeps the same SKU must take effect at the next billing cycle. Submit it as a separate request, or use the Change Metadata endpoint.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/metadatachangerequiresnextbillcycleerror"/>
    MetadataChangeRequiresNextBillCycle = 4000293,

    /// <summary>
    /// A bundle must contain at least two bundleItems.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/toofewbundleitemserror"/>
    TooFewBundleItems = 4000295,

    /// <summary>
    /// A bundle can contain at most 15 bundleItems.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/toomanybundleitemserror"/>
    TooManyBundleItems = 4000296,

    /// <summary>
    /// A resubscribe can't change a subscription between a suite and a bundle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundletypechangenotallowederror"/>
    BundleTypeChangeNotAllowed = 4000297,

    /// <summary>
    /// An error that indicates the request uses a version of the API that doesn't support multiseat purchases.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subsforgroupsrequireslatestversionerror"/>
    SubsForGroupsRequiresLatestVersion = 4000298,

    /// <summary>
    /// A bundle migration must keep every existing SKU and add none.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundlemigrateskumismatcherror"/>
    BundleMigrateSkuMismatch = 4000299,

    /// <summary>
    /// Migrating to a bundle is not supported at this time.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/bundlemigratenotsupportederror"/>
    BundleMigrateNotSupported = 4000300,

    /// <summary>
    /// An error that indicates the request includes a prorated price for a multiseat purchase.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/proratedpricenotallowedformultiseatsubscriptionerror"/>
    ProratedPriceNotAllowedForMultiSeatSubscription = 4000301,

    /// <summary>
    /// Unauthorized.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/unauthorizederror"/>
    Unauthorized = 4010000,

    /// <summary>
    /// Forbidden.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/forbiddenerror"/>
    Forbidden = 4030000,

    /// <summary>
    /// An error that indicates the subscription doesn't qualify for a renewal-date extension due to its subscription state.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/subscriptionextensionineligibleerror"/>
    SubscriptionExtensionIneligible = 4030004,

    /// <summary>
    /// An error that indicates the subscription doesn't qualify for a renewal-date extension because it has already received the maximum extensions.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/subscriptionmaxextensionerror"/>
    SubscriptionMaxExtension = 4030005,

    /// <summary>
    /// An error that indicates a subscription isn't directly eligible for a renewal date extension because the user obtained it through Family Sharing.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/familysharedsubscriptionextensionineligibleerror"/>
    FamilySharedSubscriptionExtensionIneligible = 4030007,

    /// <summary>
    /// The subscription doesn't exist.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptiondoesnotexisterror"/>
    SubscriptionDoesNotExist = 4030008,

    /// <summary>
    /// The subscription already exists.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionalreadyexistserror"/>
    SubscriptionAlreadyExists = 4030009,

    /// <summary>
    /// The subscription isn't eligible for the requested changes.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionnoteligibleerror"/>
    SubscriptionNotEligible = 4030010,

    /// <summary>
    /// The subscription is already active, and cannot be reactivated or renewed at this time.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionalreadyactiveerror"/>
    SubscriptionAlreadyActive = 4030011,

    /// <summary>
    /// The customer doesn't own the product.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/productnotownederror"/>
    ProductNotOwned = 4030013,

    /// <summary>
    /// An error that indicates when you reach the maximum number of uploaded images.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/maximumnumberofimagesreachederror"/>
    MaximumNumberOfImagesReached = 4030014,

    /// <summary>
    /// The subscription is not active.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/inactiveacasuberror"/>
    InactiveAcaSub = 4030015,

    /// <summary>
    /// An error that indicates when you reach the maximum number of uploaded messages.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/maximumnumberofmessagesreachederror"/>
    MaximumNumberOfMessagesReached = 4030016,

    /// <summary>
    /// An error that indicates the message isn't in the approved state, so you can't configure it as a default message.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/messagenotapprovederror"/>
    MessageNotApproved = 4030017,

    /// <summary>
    /// An error that indicates the image isn't in the approved state, so you can't configure it as part of a default message.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/imagenotapprovederror"/>
    ImageNotApproved = 4030018,

    /// <summary>
    /// An error that indicates the image is currently in use as part of a message, so you can't delete it.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/imageinuseerror"/>
    ImageInUse = 4030019,

    /// <summary>
    /// Insufficient funds for refund.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/insufficientfundserror"/>
    InsufficientFunds = 4030020,

    /// <summary>
    /// The transaction was already refunded.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/alreadyrefundederror"/>
    AlreadyRefunded = 4030021,

    /// <summary>
    /// The storefront changed.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/storefrontchangeerror"/>
    StorefrontChange = 4030022,

    /// <summary>
    /// The product isn't eligible for the requested operation.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/productnoteligibleerror"/>
    ProductNotEligible = 4030023,

    /// <summary>
    /// The transaction is not refundable.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/transactionnotrefundableerror"/>
    TransactionNotRefundable = 4030024,

    /// <summary>
    /// An error that indicates the App Store can't refund the transaction.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/transactioncannotberefundedcontactsupporterror"/>
    TransactionCannotBeRefundedContactSupport = 4030025,

    /// <summary>
    /// An error that indicates that passing a performance test is required before you can set a URL for the production environment.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/forbiddennopassingtesterror"/>
    ForbiddenNoPassingTest = 4030026,

    /// <summary>
    /// The subscription isn't eligible for migration because a price increase has already been communicated to the customer.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/migrationnotallowedwhenpriceincreasecommunicatederror"/>
    MigrationNotAllowedWhenPriceIncreaseCommunicated = 4030027,

    /// <summary>
    /// An error that indicates a subscription isn't eligible for a renewal date extension because the customer has access through an organization or group.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/assignedsubscriptionextensionineligibleerror"/>
    AssignedSubscriptionExtensionIneligible = 4030028,

    /// <summary>
    /// The subscription was previously migrated and can't be reactivated.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/reactivationofmigratedsubscriptionnotallowederror"/>
    ReactivationOfMigratedSubscriptionNotAllowed = 4030029,

    /// <summary>
    /// The subscription is part of a bundle and can't be reactivated individually; reactivate the bundle subscription instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/reactivationofbundleitemnotallowederror"/>
    ReactivationOfBundleItemNotAllowed = 4030030,

    /// <summary>
    /// The subscription is part of a bundle and can't be revoked individually; revoke using the bundle transaction ID instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/revokeofbundleitemnotallowederror"/>
    RevokeOfBundleItemNotAllowed = 4030031,

    /// <summary>
    /// The transaction or SKU is part of a bundle and can't be refunded individually; refund using the bundle transaction ID instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/refundofbundleitemnotallowederror"/>
    RefundOfBundleItemNotAllowed = 4030032,

    /// <summary>
    /// The subscription is part of a bundle and can't be canceled individually; cancel the bundle subscription instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/cancelofbundleitemnotallowederror"/>
    CancelOfBundleItemNotAllowed = 4030033,

    /// <summary>
    /// The transaction or SKU is part of a bundle and can't have its price changed individually; change the price using the bundle transaction ID instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/changepriceofbundleitemnotallowederror"/>
    ChangePriceOfBundleItemNotAllowed = 4030035,

    /// <summary>
    /// An error that indicates the requesting app isn't the principal app of the subscription bundle or suite.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/forbiddenappnotbundleprincipalapperror"/>
    ForbiddenAppNotBundlePrincipalApp = 4030036,

    /// <summary>
    /// The subscription has already been cancelled.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionalreadycancellederror"/>
    SubscriptionAlreadyCancelled = 4030037,

    /// <summary>
    /// An error that indicates the subscription isn't active.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/subscriptionnotactiveerror"/>
    SubscriptionNotActive = 4030039,

    /// <summary>
    /// The subscription is part of a bundle and can't have its metadata changed individually; change the metadata using the bundle transaction ID instead.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/changemetadataofbundleitemnotallowederror"/>
    ChangeMetadataOfBundleItemNotAllowed = 4030040,

    /// <summary>
    /// An error that indicates the request modifies an individual item of a bundle.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/modifyofbundleitemnotallowederror"/>
    ModifyOfBundleItemNotAllowed = 4030041,

    /// <summary>
    /// An error that indicates the migration would change how the group subscription's invitations are hosted.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/migrationinvitationmodechangenotallowederror"/>
    MigrationInvitationModeChangeNotAllowed = 4030042,

    /// <summary>
    /// Not found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/notfounderror"/>
    NotFound = 4040000,

    /// <summary>
    /// An error that indicates the App Store account wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/accountnotfounderror"/>
    AccountNotFound = 4040001,

    /// <summary>
    /// An error response that indicates the App Store account wasn't found, but you can try again.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/accountnotfoundretryableerror"/>
    AccountNotFoundRetryable = 4040002,

    /// <summary>
    /// An error that indicates the app wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/appnotfounderror"/>
    AppNotFound = 4040003,

    /// <summary>
    /// An error response that indicates the app wasn't found, but you can try again.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/appnotfoundretryableerror"/>
    AppNotFoundRetryable = 4040004,

    /// <summary>
    /// An error that indicates an original transaction identifier wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/originaltransactionidnotfounderror"/>
    OriginalTransactionIdNotFound = 4040005,

    /// <summary>
    /// An error response that indicates the original transaction identifier wasn't found, but you can try again.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/originaltransactionidnotfoundretryableerror"/>
    OriginalTransactionIdNotFoundRetryable = 4040006,

    /// <summary>
    /// An error that indicates that the App Store server couldn't find a notifications URL for your app in this environment.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/servernotificationurlnotfounderror"/>
    ServerNotificationUrlNotFound = 4040007,

    /// <summary>
    /// An error that indicates that the test notification token is expired or the test notification status isn't available.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/testnotificationnotfounderror"/>
    TestNotificationNotFound = 4040008,

    /// <summary>
    /// An error that indicates the server didn't find a subscription-renewal-date extension request for the request identifier and product identifier you provided.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/statusrequestnotfounderror"/>
    StatusRequestNotFound = 4040009,

    /// <summary>
    /// An error that indicates a transaction identifier wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/transactionidnotfounderror"/>
    TransactionIdNotFound = 4040010,

    /// <summary>
    /// An error that indicates the system can't find the image identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/imagenotfounderror"/>
    ImageNotFound = 4040014,

    /// <summary>
    /// An error that indicates the system can't find the message identifier.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/messagenotfounderror"/>
    MessageNotFound = 4040015,

    /// <summary>
    /// Product not found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/productnotfounderror"/>
    ProductNotFound = 4040016,

    /// <summary>
    /// An error the API returns if the service can't find the specified test run.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/performancetestrunnotfounderror"/>
    PerformanceTestRunNotFound = 4040018,

    /// <summary>
    /// An error response that indicates an app transaction doesn't exist for the specified customer.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/apptransactiondoesnotexisterror"/>
    AppTransactionDoesNotExist = 4040019,

    /// <summary>
    /// An error that indicates a default message isn't configured.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/defaultmessagenotfounderror"/>
    DefaultMessageNotFound = 4040020,

    /// <summary>
    /// An error that indicates that the URL for your endpoint isn't configured.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/realtimeurlnotfounderror"/>
    RealtimeUrlNotFound = 4040021,

    /// <summary>
    /// An error that indicates the group wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/groupnotfounderror"/>
    GroupNotFound = 4040022,

    /// <summary>
    /// An error that indicates the app transaction identifier wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/apptransactionidnotfounderror"/>
    AppTransactionIdNotFound = 4040023,

    /// <summary>
    /// An error that indicates the seat claim identifier wasn't found.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/seatclaimidnotfounderror"/>
    SeatClaimIdNotFound = 4040025,

    /// <summary>
    /// An error that indicates the image identifier already exists.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/imagealreadyexistserror"/>
    ImageAlreadyExists = 4090000,

    /// <summary>
    /// An error that indicates the message identifier already exists.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/messagealreadyexistserror"/>
    MessageAlreadyExists = 4090001,

    /// <summary>
    /// An error that indicates that the request exceeded the rate limit.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/ratelimitexceedederror"/>
    RateLimitExceeded = 4290000,

    /// <summary>
    /// An error that indicates a general internal error.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/generalinternalerror"/>
    GeneralInternal = 5000000,

    /// <summary>
    /// An error response that indicates an unknown error occurred, but you can try again.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/generalinternalretryableerror"/>
    GeneralInternalRetryable = 5000001
}
