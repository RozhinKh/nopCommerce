namespace Nop.Services.Common
{
    /// <summary>
    /// Checkout attribute helper
    /// </summary>
    public partial interface IAddressAttributeFormatter
    {
        /// <summary>
        /// Formats attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <param name="serapator">Serapator</param>
        /// <param name="htmlEncode">A value indicating whether to encode (HTML) values</param>
        /// <returns>Attributes</returns>
        string FormatAttributes(string attributesXml,
            string serapator = "<br />", 
            bool htmlEncode = true);

        /// <summary>
        /// Formats attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <param name="serapator">Serapator</param>
        /// <param name="htmlEncode">A value indicating whether to encode (HTML) values</param>
        /// <param name="convertPlainTextToHtml">A value indicating whether to convert plain text to HTML (newlines to br tags)</param>
        /// <returns>Attributes</returns>
        string FormatAttributes(string attributesXml,
            string serapator, 
            bool htmlEncode,
            bool convertPlainTextToHtml);
    }
}
