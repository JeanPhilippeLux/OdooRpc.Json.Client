using Newtonsoft.Json;
using OdooRpc.Json.Client.Attributes;
using OdooRpc.Json.Client.Converters;
using OdooRpc.Json.Client.Models;

namespace OdooRpc.Json.Client.Shared.Models
{
    [OdooTableName("loyalty.rule")]
    [JsonConverter(typeof(OdooModelConverter))]
    public class LoyaltyRuleOdooModel : IOdooModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        // loyalty.program
        [JsonProperty("program_id")]
        public long? ProgramId { get; set; }

        // "auto" ou "with_code" (code promo partagé, ex. « CANDLE »).
        [JsonProperty("mode")]
        public string Mode { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        // Code-barres du code promo (module pos_loyalty).
        [JsonProperty("promo_barcode")]
        public string PromoBarcode { get; set; }

        [JsonProperty("minimum_qty")]
        public double? MinimumQty { get; set; }

        [JsonProperty("minimum_amount")]
        public double? MinimumAmount { get; set; }

        // "incl" (TVAC) ou "excl" (HTVA).
        [JsonProperty("minimum_amount_tax_mode")]
        public string MinimumAmountTaxMode { get; set; }
    }
}
