#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OrganizationCostQuantityUnit : global::System.IEquatable<OrganizationCostQuantityUnit>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? OrganizationCostQuantityUnitVariant1 { get; init; }
#else
        public string? OrganizationCostQuantityUnitVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationCostQuantityUnitVariant1))]
#endif
        public bool IsOrganizationCostQuantityUnitVariant1 => OrganizationCostQuantityUnitVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationCostQuantityUnitVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = OrganizationCostQuantityUnitVariant1;
            return IsOrganizationCostQuantityUnitVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickOrganizationCostQuantityUnitVariant1() => OrganizationCostQuantityUnitVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationCostQuantityUnitVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? Enum { get; init; }
#else
        public global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? Enum { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enum))]
#endif
        public bool IsEnum => Enum != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnum(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? value)
        {
            value = Enum;
            return IsEnum;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum PickEnum() => Enum is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enum' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OrganizationCostQuantityUnit(string value) => new OrganizationCostQuantityUnit((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(OrganizationCostQuantityUnit @this) => @this.OrganizationCostQuantityUnitVariant1;

        /// <summary>
        ///
        /// </summary>
        public OrganizationCostQuantityUnit(string? value)
        {
            OrganizationCostQuantityUnitVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OrganizationCostQuantityUnit FromOrganizationCostQuantityUnitVariant1(string? value) => new OrganizationCostQuantityUnit(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OrganizationCostQuantityUnit(global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum value) => new OrganizationCostQuantityUnit((global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?(OrganizationCostQuantityUnit @this) => @this.Enum;

        /// <summary>
        ///
        /// </summary>
        public OrganizationCostQuantityUnit(global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? value)
        {
            Enum = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OrganizationCostQuantityUnit FromEnum(global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? value) => new OrganizationCostQuantityUnit(value);

        /// <summary>
        ///
        /// </summary>
        public OrganizationCostQuantityUnit(
            string? organizationCostQuantityUnitVariant1,
            global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum? @enum
            )
        {
            OrganizationCostQuantityUnitVariant1 = organizationCostQuantityUnitVariant1;
            Enum = @enum;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Enum as object ??
            OrganizationCostQuantityUnitVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OrganizationCostQuantityUnitVariant1?.ToString() ??
            Enum?.ToValueString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrganizationCostQuantityUnitVariant1 || IsEnum;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? organizationCostQuantityUnitVariant1 = null,
            global::System.Func<global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?, TResult>? @enum = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OrganizationCostQuantityUnitVariant1 is { } __value0 && organizationCostQuantityUnitVariant1 != null)
            {
                return organizationCostQuantityUnitVariant1(__value0);
            }
            else if (Enum is { } __value1 && @enum != null)
            {
                return @enum(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? organizationCostQuantityUnitVariant1 = null,

            global::System.Action<global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?>? @enum = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OrganizationCostQuantityUnitVariant1 is { } __value0)
            {
                organizationCostQuantityUnitVariant1?.Invoke(__value0);
            }
            else if (Enum is { } __value1)
            {
                @enum?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? organizationCostQuantityUnitVariant1 = null,
            global::System.Action<global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?>? @enum = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OrganizationCostQuantityUnitVariant1 is { } __value0)
            {
                organizationCostQuantityUnitVariant1?.Invoke(__value0);
            }
            else if (Enum is { } __value1)
            {
                @enum?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OrganizationCostQuantityUnitVariant1,
                typeof(string),
                Enum,
                typeof(global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum),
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
        public bool Equals(OrganizationCostQuantityUnit other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(OrganizationCostQuantityUnitVariant1, other.OrganizationCostQuantityUnitVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OrganizationCostQuantityUnitEnum?>.Default.Equals(Enum, other.Enum)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OrganizationCostQuantityUnit obj1, OrganizationCostQuantityUnit obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OrganizationCostQuantityUnit>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OrganizationCostQuantityUnit obj1, OrganizationCostQuantityUnit obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OrganizationCostQuantityUnit o && Equals(o);
        }
    }
}
