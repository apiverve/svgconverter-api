using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.SVGConverter
{
    /// <summary>
    /// Query options for the SVG Converter API
    /// </summary>
    public class SVGConverterQueryOptions
    {
        /// <summary>
        /// Upload an SVG file to convert
        /// </summary>
        [JsonProperty("image")]
        public string Image { get; set; }

        /// <summary>
        /// Target format
        /// </summary>
        [JsonProperty("outputFormat")]
        public string OutputFormat { get; set; }

        /// <summary>
        /// Output quality (applies to jpg/webp)
        /// </summary>
        [JsonProperty("quality")]
        public int? Quality { get; set; }

        /// <summary>
        /// Maximum width in pixels (maintains aspect ratio). The SVG is rendered sharp at up to this size, so it also enlarges a small logo or icon
        /// </summary>
        [JsonProperty("maxWidth")]
        public int? MaxWidth { get; set; }

        /// <summary>
        /// Maximum height in pixels (maintains aspect ratio). The SVG is rendered sharp at up to this size, so it also enlarges a small logo or icon
        /// </summary>
        [JsonProperty("maxHeight")]
        public int? MaxHeight { get; set; }
    }
}
