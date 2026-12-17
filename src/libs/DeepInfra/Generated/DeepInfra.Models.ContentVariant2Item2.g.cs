#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ContentVariant2Item2 : global::System.IEquatable<ContentVariant2Item2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionUserMessageContentVariant2ItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartText? Text { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartText? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartText? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartText PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartImage? ImageUrl { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartImage? ImageUrl { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageUrl))]
#endif
        public bool IsImageUrl => ImageUrl != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageUrl(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartImage? value)
        {
            value = ImageUrl;
            return IsImageUrl;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartImage PickImageUrl() => ImageUrl is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageUrl' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartAudio? InputAudio { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartAudio? InputAudio { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputAudio))]
#endif
        public bool IsInputAudio => InputAudio != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputAudio(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartAudio? value)
        {
            value = InputAudio;
            return IsInputAudio;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartAudio PickInputAudio() => InputAudio is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputAudio' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartAudioURL? AudioUrl { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartAudioURL? AudioUrl { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AudioUrl))]
#endif
        public bool IsAudioUrl => AudioUrl != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAudioUrl(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartAudioURL? value)
        {
            value = AudioUrl;
            return IsAudioUrl;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartAudioURL PickAudioUrl() => AudioUrl is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AudioUrl' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartVideo? VideoUrl { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartVideo? VideoUrl { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoUrl))]
#endif
        public bool IsVideoUrl => VideoUrl != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoUrl(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartVideo? value)
        {
            value = VideoUrl;
            return IsVideoUrl;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartVideo PickVideoUrl() => VideoUrl is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoUrl' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::DeepInfra.ChatCompletionContentPartFile? File { get; init; }
#else
        public global::DeepInfra.ChatCompletionContentPartFile? File { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(File))]
#endif
        public bool IsFile => File != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFile(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::DeepInfra.ChatCompletionContentPartFile? value)
        {
            value = File;
            return IsFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::DeepInfra.ChatCompletionContentPartFile PickFile() => File is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'File' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartText value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartText?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartText?(ContentVariant2Item2 @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartText? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromText(global::DeepInfra.ChatCompletionContentPartText? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartImage value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartImage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartImage?(ContentVariant2Item2 @this) => @this.ImageUrl;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartImage? value)
        {
            ImageUrl = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromImageUrl(global::DeepInfra.ChatCompletionContentPartImage? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartAudio value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartAudio?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartAudio?(ContentVariant2Item2 @this) => @this.InputAudio;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartAudio? value)
        {
            InputAudio = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromInputAudio(global::DeepInfra.ChatCompletionContentPartAudio? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartAudioURL value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartAudioURL?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartAudioURL?(ContentVariant2Item2 @this) => @this.AudioUrl;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartAudioURL? value)
        {
            AudioUrl = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromAudioUrl(global::DeepInfra.ChatCompletionContentPartAudioURL? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartVideo value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartVideo?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartVideo?(ContentVariant2Item2 @this) => @this.VideoUrl;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartVideo? value)
        {
            VideoUrl = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromVideoUrl(global::DeepInfra.ChatCompletionContentPartVideo? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartFile value) => new ContentVariant2Item2((global::DeepInfra.ChatCompletionContentPartFile?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::DeepInfra.ChatCompletionContentPartFile?(ContentVariant2Item2 @this) => @this.File;

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(global::DeepInfra.ChatCompletionContentPartFile? value)
        {
            File = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentVariant2Item2 FromFile(global::DeepInfra.ChatCompletionContentPartFile? value) => new ContentVariant2Item2(value);

        /// <summary>
        ///
        /// </summary>
        public ContentVariant2Item2(
            global::DeepInfra.ChatCompletionUserMessageContentVariant2ItemDiscriminatorType? type,
            global::DeepInfra.ChatCompletionContentPartText? text,
            global::DeepInfra.ChatCompletionContentPartImage? imageUrl,
            global::DeepInfra.ChatCompletionContentPartAudio? inputAudio,
            global::DeepInfra.ChatCompletionContentPartAudioURL? audioUrl,
            global::DeepInfra.ChatCompletionContentPartVideo? videoUrl,
            global::DeepInfra.ChatCompletionContentPartFile? file
            )
        {
            Type = type;

            Text = text;
            ImageUrl = imageUrl;
            InputAudio = inputAudio;
            AudioUrl = audioUrl;
            VideoUrl = videoUrl;
            File = file;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            File as object ??
            VideoUrl as object ??
            AudioUrl as object ??
            InputAudio as object ??
            ImageUrl as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            ImageUrl?.ToString() ??
            InputAudio?.ToString() ??
            AudioUrl?.ToString() ??
            VideoUrl?.ToString() ??
            File?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsImageUrl && !IsInputAudio && !IsAudioUrl && !IsVideoUrl && !IsFile || !IsText && IsImageUrl && !IsInputAudio && !IsAudioUrl && !IsVideoUrl && !IsFile || !IsText && !IsImageUrl && IsInputAudio && !IsAudioUrl && !IsVideoUrl && !IsFile || !IsText && !IsImageUrl && !IsInputAudio && IsAudioUrl && !IsVideoUrl && !IsFile || !IsText && !IsImageUrl && !IsInputAudio && !IsAudioUrl && IsVideoUrl && !IsFile || !IsText && !IsImageUrl && !IsInputAudio && !IsAudioUrl && !IsVideoUrl && IsFile;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::DeepInfra.ChatCompletionContentPartText, TResult>? text = null,
            global::System.Func<global::DeepInfra.ChatCompletionContentPartImage, TResult>? imageUrl = null,
            global::System.Func<global::DeepInfra.ChatCompletionContentPartAudio, TResult>? inputAudio = null,
            global::System.Func<global::DeepInfra.ChatCompletionContentPartAudioURL, TResult>? audioUrl = null,
            global::System.Func<global::DeepInfra.ChatCompletionContentPartVideo, TResult>? videoUrl = null,
            global::System.Func<global::DeepInfra.ChatCompletionContentPartFile, TResult>? file = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (ImageUrl is { } __value1 && imageUrl != null)
            {
                return imageUrl(__value1);
            }
            else if (InputAudio is { } __value2 && inputAudio != null)
            {
                return inputAudio(__value2);
            }
            else if (AudioUrl is { } __value3 && audioUrl != null)
            {
                return audioUrl(__value3);
            }
            else if (VideoUrl is { } __value4 && videoUrl != null)
            {
                return videoUrl(__value4);
            }
            else if (File is { } __value5 && file != null)
            {
                return file(__value5);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::DeepInfra.ChatCompletionContentPartText>? text = null,

            global::System.Action<global::DeepInfra.ChatCompletionContentPartImage>? imageUrl = null,

            global::System.Action<global::DeepInfra.ChatCompletionContentPartAudio>? inputAudio = null,

            global::System.Action<global::DeepInfra.ChatCompletionContentPartAudioURL>? audioUrl = null,

            global::System.Action<global::DeepInfra.ChatCompletionContentPartVideo>? videoUrl = null,

            global::System.Action<global::DeepInfra.ChatCompletionContentPartFile>? file = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (ImageUrl is { } __value1)
            {
                imageUrl?.Invoke(__value1);
            }
            else if (InputAudio is { } __value2)
            {
                inputAudio?.Invoke(__value2);
            }
            else if (AudioUrl is { } __value3)
            {
                audioUrl?.Invoke(__value3);
            }
            else if (VideoUrl is { } __value4)
            {
                videoUrl?.Invoke(__value4);
            }
            else if (File is { } __value5)
            {
                file?.Invoke(__value5);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::DeepInfra.ChatCompletionContentPartText>? text = null,
            global::System.Action<global::DeepInfra.ChatCompletionContentPartImage>? imageUrl = null,
            global::System.Action<global::DeepInfra.ChatCompletionContentPartAudio>? inputAudio = null,
            global::System.Action<global::DeepInfra.ChatCompletionContentPartAudioURL>? audioUrl = null,
            global::System.Action<global::DeepInfra.ChatCompletionContentPartVideo>? videoUrl = null,
            global::System.Action<global::DeepInfra.ChatCompletionContentPartFile>? file = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (ImageUrl is { } __value1)
            {
                imageUrl?.Invoke(__value1);
            }
            else if (InputAudio is { } __value2)
            {
                inputAudio?.Invoke(__value2);
            }
            else if (AudioUrl is { } __value3)
            {
                audioUrl?.Invoke(__value3);
            }
            else if (VideoUrl is { } __value4)
            {
                videoUrl?.Invoke(__value4);
            }
            else if (File is { } __value5)
            {
                file?.Invoke(__value5);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::DeepInfra.ChatCompletionContentPartText),
                ImageUrl,
                typeof(global::DeepInfra.ChatCompletionContentPartImage),
                InputAudio,
                typeof(global::DeepInfra.ChatCompletionContentPartAudio),
                AudioUrl,
                typeof(global::DeepInfra.ChatCompletionContentPartAudioURL),
                VideoUrl,
                typeof(global::DeepInfra.ChatCompletionContentPartVideo),
                File,
                typeof(global::DeepInfra.ChatCompletionContentPartFile),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ContentVariant2Item2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartText?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartImage?>.Default.Equals(ImageUrl, other.ImageUrl) &&
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartAudio?>.Default.Equals(InputAudio, other.InputAudio) &&
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartAudioURL?>.Default.Equals(AudioUrl, other.AudioUrl) &&
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartVideo?>.Default.Equals(VideoUrl, other.VideoUrl) &&
                global::System.Collections.Generic.EqualityComparer<global::DeepInfra.ChatCompletionContentPartFile?>.Default.Equals(File, other.File)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ContentVariant2Item2 obj1, ContentVariant2Item2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ContentVariant2Item2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ContentVariant2Item2 obj1, ContentVariant2Item2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ContentVariant2Item2 o && Equals(o);
        }
    }
}
