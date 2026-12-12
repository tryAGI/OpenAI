#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateResponse : global::System.IEquatable<CreateResponse>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CreateResponseProperties? Properties { get; init; }
#else
        public global::tryAGI.OpenAI.CreateResponseProperties? Properties { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Properties))]
#endif
        public bool IsProperties => Properties != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProperties(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CreateResponseProperties? value)
        {
            value = Properties;
            return IsProperties;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateResponseProperties PickProperties() => Properties is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Properties' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CreateResponseVariant2? CreateResponseVariant2 { get; init; }
#else
        public global::tryAGI.OpenAI.CreateResponseVariant2? CreateResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateResponseVariant2))]
#endif
        public bool IsCreateResponseVariant2 => CreateResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CreateResponseVariant2? value)
        {
            value = CreateResponseVariant2;
            return IsCreateResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateResponseVariant2 PickCreateResponseVariant2() => CreateResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateResponse(global::tryAGI.OpenAI.CreateResponseProperties value) => new CreateResponse((global::tryAGI.OpenAI.CreateResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CreateResponseProperties?(CreateResponse @this) => @this.Properties;

        /// <summary>
        ///
        /// </summary>
        public CreateResponse(global::tryAGI.OpenAI.CreateResponseProperties? value)
        {
            Properties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateResponse FromProperties(global::tryAGI.OpenAI.CreateResponseProperties? value) => new CreateResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateResponse(global::tryAGI.OpenAI.CreateResponseVariant2 value) => new CreateResponse((global::tryAGI.OpenAI.CreateResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CreateResponseVariant2?(CreateResponse @this) => @this.CreateResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public CreateResponse(global::tryAGI.OpenAI.CreateResponseVariant2? value)
        {
            CreateResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateResponse FromCreateResponseVariant2(global::tryAGI.OpenAI.CreateResponseVariant2? value) => new CreateResponse(value);

        /// <summary>
        ///
        /// </summary>
        public CreateResponse(
            global::tryAGI.OpenAI.CreateResponseProperties? properties,
            global::tryAGI.OpenAI.CreateResponseVariant2? createResponseVariant2
            )
        {
            Properties = properties;
            CreateResponseVariant2 = createResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CreateResponseVariant2 as object ??
            Properties as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Properties?.ToString() ??
            CreateResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsProperties && IsCreateResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.CreateResponseProperties?, TResult>? properties = null,
            global::System.Func<global::tryAGI.OpenAI.CreateResponseVariant2, TResult>? createResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0 && properties != null)
            {
                return properties(__value0);
            }
            else if (CreateResponseVariant2 is { } __value1 && createResponseVariant2 != null)
            {
                return createResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.CreateResponseProperties?>? properties = null,

            global::System.Action<global::tryAGI.OpenAI.CreateResponseVariant2>? createResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0)
            {
                properties?.Invoke(__value0);
            }
            else if (CreateResponseVariant2 is { } __value1)
            {
                createResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.CreateResponseProperties?>? properties = null,
            global::System.Action<global::tryAGI.OpenAI.CreateResponseVariant2>? createResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0)
            {
                properties?.Invoke(__value0);
            }
            else if (CreateResponseVariant2 is { } __value1)
            {
                createResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Properties,
                typeof(global::tryAGI.OpenAI.CreateResponseProperties),
                CreateResponseVariant2,
                typeof(global::tryAGI.OpenAI.CreateResponseVariant2),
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
        public bool Equals(CreateResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CreateResponseProperties?>.Default.Equals(Properties, other.Properties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CreateResponseVariant2?>.Default.Equals(CreateResponseVariant2, other.CreateResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateResponse obj1, CreateResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateResponse obj1, CreateResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateResponse o && Equals(o);
        }
    }
}
