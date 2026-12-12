#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateResponseProperties : global::System.IEquatable<CreateResponseProperties>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CreateModelResponseProperties? Model { get; init; }
#else
        public global::tryAGI.OpenAI.CreateModelResponseProperties? Model { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Model))]
#endif
        public bool IsModel => Model != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CreateModelResponseProperties? value)
        {
            value = Model;
            return IsModel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateModelResponseProperties PickModel() => Model is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Model' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseProperties? ResponseProperties { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseProperties? ResponseProperties { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseProperties))]
#endif
        public bool IsResponseProperties => ResponseProperties != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseProperties(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseProperties? value)
        {
            value = ResponseProperties;
            return IsResponseProperties;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseProperties PickResponseProperties() => ResponseProperties is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseProperties' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? CreateResponsePropertiesVariant3 { get; init; }
#else
        public global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? CreateResponsePropertiesVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateResponsePropertiesVariant3))]
#endif
        public bool IsCreateResponsePropertiesVariant3 => CreateResponsePropertiesVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateResponsePropertiesVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? value)
        {
            value = CreateResponsePropertiesVariant3;
            return IsCreateResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateResponsePropertiesVariant3 PickCreateResponsePropertiesVariant3() => CreateResponsePropertiesVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateResponsePropertiesVariant3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateResponseProperties(global::tryAGI.OpenAI.CreateModelResponseProperties value) => new CreateResponseProperties((global::tryAGI.OpenAI.CreateModelResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CreateModelResponseProperties?(CreateResponseProperties @this) => @this.Model;

        /// <summary>
        ///
        /// </summary>
        public CreateResponseProperties(global::tryAGI.OpenAI.CreateModelResponseProperties? value)
        {
            Model = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateResponseProperties FromModel(global::tryAGI.OpenAI.CreateModelResponseProperties? value) => new CreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateResponseProperties(global::tryAGI.OpenAI.ResponseProperties value) => new CreateResponseProperties((global::tryAGI.OpenAI.ResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseProperties?(CreateResponseProperties @this) => @this.ResponseProperties;

        /// <summary>
        ///
        /// </summary>
        public CreateResponseProperties(global::tryAGI.OpenAI.ResponseProperties? value)
        {
            ResponseProperties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateResponseProperties FromResponseProperties(global::tryAGI.OpenAI.ResponseProperties? value) => new CreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateResponseProperties(global::tryAGI.OpenAI.CreateResponsePropertiesVariant3 value) => new CreateResponseProperties((global::tryAGI.OpenAI.CreateResponsePropertiesVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CreateResponsePropertiesVariant3?(CreateResponseProperties @this) => @this.CreateResponsePropertiesVariant3;

        /// <summary>
        ///
        /// </summary>
        public CreateResponseProperties(global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? value)
        {
            CreateResponsePropertiesVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateResponseProperties FromCreateResponsePropertiesVariant3(global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? value) => new CreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public CreateResponseProperties(
            global::tryAGI.OpenAI.CreateModelResponseProperties? model,
            global::tryAGI.OpenAI.ResponseProperties? responseProperties,
            global::tryAGI.OpenAI.CreateResponsePropertiesVariant3? createResponsePropertiesVariant3
            )
        {
            Model = model;
            ResponseProperties = responseProperties;
            CreateResponsePropertiesVariant3 = createResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CreateResponsePropertiesVariant3 as object ??
            ResponseProperties as object ??
            Model as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Model?.ToString() ??
            ResponseProperties?.ToString() ??
            CreateResponsePropertiesVariant3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModel && IsResponseProperties && IsCreateResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.CreateModelResponseProperties?, TResult>? model = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseProperties, TResult>? responseProperties = null,
            global::System.Func<global::tryAGI.OpenAI.CreateResponsePropertiesVariant3, TResult>? createResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0 && model != null)
            {
                return model(__value0);
            }
            else if (ResponseProperties is { } __value1 && responseProperties != null)
            {
                return responseProperties(__value1);
            }
            else if (CreateResponsePropertiesVariant3 is { } __value2 && createResponsePropertiesVariant3 != null)
            {
                return createResponsePropertiesVariant3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.CreateModelResponseProperties?>? model = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseProperties>? responseProperties = null,

            global::System.Action<global::tryAGI.OpenAI.CreateResponsePropertiesVariant3>? createResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (ResponseProperties is { } __value1)
            {
                responseProperties?.Invoke(__value1);
            }
            else if (CreateResponsePropertiesVariant3 is { } __value2)
            {
                createResponsePropertiesVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.CreateModelResponseProperties?>? model = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseProperties>? responseProperties = null,
            global::System.Action<global::tryAGI.OpenAI.CreateResponsePropertiesVariant3>? createResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (ResponseProperties is { } __value1)
            {
                responseProperties?.Invoke(__value1);
            }
            else if (CreateResponsePropertiesVariant3 is { } __value2)
            {
                createResponsePropertiesVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Model,
                typeof(global::tryAGI.OpenAI.CreateModelResponseProperties),
                ResponseProperties,
                typeof(global::tryAGI.OpenAI.ResponseProperties),
                CreateResponsePropertiesVariant3,
                typeof(global::tryAGI.OpenAI.CreateResponsePropertiesVariant3),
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
        public bool Equals(CreateResponseProperties other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CreateModelResponseProperties?>.Default.Equals(Model, other.Model) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseProperties?>.Default.Equals(ResponseProperties, other.ResponseProperties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CreateResponsePropertiesVariant3?>.Default.Equals(CreateResponsePropertiesVariant3, other.CreateResponsePropertiesVariant3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateResponseProperties obj1, CreateResponseProperties obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateResponseProperties>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateResponseProperties obj1, CreateResponseProperties obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateResponseProperties o && Equals(o);
        }
    }
}
