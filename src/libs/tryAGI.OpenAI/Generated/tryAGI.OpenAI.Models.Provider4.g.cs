#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The external storage provider configuration.
    /// </summary>
    public readonly partial struct Provider4 : global::System.IEquatable<Provider4>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? Aws { get; init; }
#else
        public global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? Aws { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Aws))]
#endif
        public bool IsAws => Aws != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAws(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? value)
        {
            value = Aws;
            return IsAws;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AwsExternalStorageProviderResponse PickAws() => Aws is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Aws' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? Azure { get; init; }
#else
        public global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? Azure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Azure))]
#endif
        public bool IsAzure => Azure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAzure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? value)
        {
            value = Azure;
            return IsAzure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AzureExternalStorageProviderResponse PickAzure() => Azure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Azure' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? Gcp { get; init; }
#else
        public global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? Gcp { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Gcp))]
#endif
        public bool IsGcp => Gcp != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGcp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? value)
        {
            value = Gcp;
            return IsGcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.GcpExternalStorageProviderResponse PickGcp() => Gcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Gcp' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.OciExternalStorageProviderResponse? Oci { get; init; }
#else
        public global::tryAGI.OpenAI.OciExternalStorageProviderResponse? Oci { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oci))]
#endif
        public bool IsOci => Oci != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOci(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.OciExternalStorageProviderResponse? value)
        {
            value = Oci;
            return IsOci;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.OciExternalStorageProviderResponse PickOci() => Oci is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oci' but the value was {ToString()}.");

        /// <summary>
        /// Registration of a custom endpoint. The audit event records only the provider type.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? CustomEndpoint { get; init; }
#else
        public global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? CustomEndpoint { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomEndpoint))]
#endif
        public bool IsCustomEndpoint => CustomEndpoint != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomEndpoint(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? value)
        {
            value = CustomEndpoint;
            return IsCustomEndpoint;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5 PickCustomEndpoint() => CustomEndpoint is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomEndpoint' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Provider4(global::tryAGI.OpenAI.AwsExternalStorageProviderResponse value) => new Provider4((global::tryAGI.OpenAI.AwsExternalStorageProviderResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AwsExternalStorageProviderResponse?(Provider4 @this) => @this.Aws;

        /// <summary>
        ///
        /// </summary>
        public Provider4(global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? value)
        {
            Aws = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Provider4 FromAws(global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? value) => new Provider4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Provider4(global::tryAGI.OpenAI.AzureExternalStorageProviderResponse value) => new Provider4((global::tryAGI.OpenAI.AzureExternalStorageProviderResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AzureExternalStorageProviderResponse?(Provider4 @this) => @this.Azure;

        /// <summary>
        ///
        /// </summary>
        public Provider4(global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? value)
        {
            Azure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Provider4 FromAzure(global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? value) => new Provider4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Provider4(global::tryAGI.OpenAI.GcpExternalStorageProviderResponse value) => new Provider4((global::tryAGI.OpenAI.GcpExternalStorageProviderResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.GcpExternalStorageProviderResponse?(Provider4 @this) => @this.Gcp;

        /// <summary>
        ///
        /// </summary>
        public Provider4(global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? value)
        {
            Gcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Provider4 FromGcp(global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? value) => new Provider4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Provider4(global::tryAGI.OpenAI.OciExternalStorageProviderResponse value) => new Provider4((global::tryAGI.OpenAI.OciExternalStorageProviderResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OciExternalStorageProviderResponse?(Provider4 @this) => @this.Oci;

        /// <summary>
        ///
        /// </summary>
        public Provider4(global::tryAGI.OpenAI.OciExternalStorageProviderResponse? value)
        {
            Oci = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Provider4 FromOci(global::tryAGI.OpenAI.OciExternalStorageProviderResponse? value) => new Provider4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Provider4(global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5 value) => new Provider4((global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5?(Provider4 @this) => @this.CustomEndpoint;

        /// <summary>
        ///
        /// </summary>
        public Provider4(global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? value)
        {
            CustomEndpoint = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Provider4 FromCustomEndpoint(global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? value) => new Provider4(value);

        /// <summary>
        ///
        /// </summary>
        public Provider4(
            global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderDiscriminatorType? type,
            global::tryAGI.OpenAI.AwsExternalStorageProviderResponse? aws,
            global::tryAGI.OpenAI.AzureExternalStorageProviderResponse? azure,
            global::tryAGI.OpenAI.GcpExternalStorageProviderResponse? gcp,
            global::tryAGI.OpenAI.OciExternalStorageProviderResponse? oci,
            global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5? customEndpoint
            )
        {
            Type = type;

            Aws = aws;
            Azure = azure;
            Gcp = gcp;
            Oci = oci;
            CustomEndpoint = customEndpoint;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CustomEndpoint as object ??
            Oci as object ??
            Gcp as object ??
            Azure as object ??
            Aws as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Aws?.ToString() ??
            Azure?.ToString() ??
            Gcp?.ToString() ??
            Oci?.ToString() ??
            CustomEndpoint?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAws && !IsAzure && !IsGcp && !IsOci && !IsCustomEndpoint || !IsAws && IsAzure && !IsGcp && !IsOci && !IsCustomEndpoint || !IsAws && !IsAzure && IsGcp && !IsOci && !IsCustomEndpoint || !IsAws && !IsAzure && !IsGcp && IsOci && !IsCustomEndpoint || !IsAws && !IsAzure && !IsGcp && !IsOci && IsCustomEndpoint;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.AwsExternalStorageProviderResponse, TResult>? aws = null,
            global::System.Func<global::tryAGI.OpenAI.AzureExternalStorageProviderResponse, TResult>? azure = null,
            global::System.Func<global::tryAGI.OpenAI.GcpExternalStorageProviderResponse, TResult>? gcp = null,
            global::System.Func<global::tryAGI.OpenAI.OciExternalStorageProviderResponse, TResult>? oci = null,
            global::System.Func<global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5, TResult>? customEndpoint = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Aws is { } __value0 && aws != null)
            {
                return aws(__value0);
            }
            else if (Azure is { } __value1 && azure != null)
            {
                return azure(__value1);
            }
            else if (Gcp is { } __value2 && gcp != null)
            {
                return gcp(__value2);
            }
            else if (Oci is { } __value3 && oci != null)
            {
                return oci(__value3);
            }
            else if (CustomEndpoint is { } __value4 && customEndpoint != null)
            {
                return customEndpoint(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.AwsExternalStorageProviderResponse>? aws = null,

            global::System.Action<global::tryAGI.OpenAI.AzureExternalStorageProviderResponse>? azure = null,

            global::System.Action<global::tryAGI.OpenAI.GcpExternalStorageProviderResponse>? gcp = null,

            global::System.Action<global::tryAGI.OpenAI.OciExternalStorageProviderResponse>? oci = null,

            global::System.Action<global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5>? customEndpoint = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Aws is { } __value0)
            {
                aws?.Invoke(__value0);
            }
            else if (Azure is { } __value1)
            {
                azure?.Invoke(__value1);
            }
            else if (Gcp is { } __value2)
            {
                gcp?.Invoke(__value2);
            }
            else if (Oci is { } __value3)
            {
                oci?.Invoke(__value3);
            }
            else if (CustomEndpoint is { } __value4)
            {
                customEndpoint?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.AwsExternalStorageProviderResponse>? aws = null,
            global::System.Action<global::tryAGI.OpenAI.AzureExternalStorageProviderResponse>? azure = null,
            global::System.Action<global::tryAGI.OpenAI.GcpExternalStorageProviderResponse>? gcp = null,
            global::System.Action<global::tryAGI.OpenAI.OciExternalStorageProviderResponse>? oci = null,
            global::System.Action<global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5>? customEndpoint = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Aws is { } __value0)
            {
                aws?.Invoke(__value0);
            }
            else if (Azure is { } __value1)
            {
                azure?.Invoke(__value1);
            }
            else if (Gcp is { } __value2)
            {
                gcp?.Invoke(__value2);
            }
            else if (Oci is { } __value3)
            {
                oci?.Invoke(__value3);
            }
            else if (CustomEndpoint is { } __value4)
            {
                customEndpoint?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Aws,
                typeof(global::tryAGI.OpenAI.AwsExternalStorageProviderResponse),
                Azure,
                typeof(global::tryAGI.OpenAI.AzureExternalStorageProviderResponse),
                Gcp,
                typeof(global::tryAGI.OpenAI.GcpExternalStorageProviderResponse),
                Oci,
                typeof(global::tryAGI.OpenAI.OciExternalStorageProviderResponse),
                CustomEndpoint,
                typeof(global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5),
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
        public bool Equals(Provider4 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AwsExternalStorageProviderResponse?>.Default.Equals(Aws, other.Aws) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AzureExternalStorageProviderResponse?>.Default.Equals(Azure, other.Azure) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.GcpExternalStorageProviderResponse?>.Default.Equals(Gcp, other.Gcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OciExternalStorageProviderResponse?>.Default.Equals(Oci, other.Oci) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderVariant5?>.Default.Equals(CustomEndpoint, other.CustomEndpoint)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Provider4 obj1, Provider4 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Provider4>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Provider4 obj1, Provider4 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Provider4 o && Equals(o);
        }
    }
}
