
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatCompletionUserMessageContentVariant2ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AudioUrl,
        /// <summary>
        ///
        /// </summary>
        File,
        /// <summary>
        ///
        /// </summary>
        ImageUrl,
        /// <summary>
        ///
        /// </summary>
        InputAudio,
        /// <summary>
        ///
        /// </summary>
        Text,
        /// <summary>
        ///
        /// </summary>
        VideoUrl,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionUserMessageContentVariant2ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionUserMessageContentVariant2ItemDiscriminatorType value)
        {
            return value switch
            {
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.AudioUrl => "audio_url",
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.File => "file",
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.ImageUrl => "image_url",
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.InputAudio => "input_audio",
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.Text => "text",
                ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.VideoUrl => "video_url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionUserMessageContentVariant2ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "audio_url" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.AudioUrl,
                "file" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.File,
                "image_url" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.ImageUrl,
                "input_audio" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.InputAudio,
                "text" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.Text,
                "video_url" => ChatCompletionUserMessageContentVariant2ItemDiscriminatorType.VideoUrl,
                _ => null,
            };
        }
    }
}