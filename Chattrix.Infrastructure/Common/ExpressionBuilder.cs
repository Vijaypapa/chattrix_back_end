using Chattrix.Domain.Common.Custom.Shared;
using System.Linq.Expressions;
using System.Reflection;


namespace TLAB.Infrastructure.Common
{
    public class ExpressionBuilder
    {
        // Define some of our default filtering options
        private static MethodInfo containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
        private static MethodInfo startsWithMethod = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
        private static MethodInfo endsWithMethod = typeof(string).GetMethod("EndsWith", new[] { typeof(string) });

        public static Expression<Func<T, bool>> GetExpression<T>(List<GridHelper.Filter> filters)
        {
            // No filters passed in #KickIT
            if (filters.Count == 0)
                return null;

            // Create the parameter for the ObjectType (typically the 'x' in your expression (x => 'x')
            // The "parm" string is used strictly for debugging purposes
            ParameterExpression param = Expression.Parameter(typeof(T), "parm");

            // Store the result of a calculated Expression
            Expression exp = null;

            if (filters.Count > 0)
            {
                for (int i = 0; i < filters.Count; i++)
                {
                    if (exp == null)
                        exp = GetExpression<T>(param, filters[i]);
                    else
                        exp = Expression.AndAlso(exp, GetExpression<T>(param, filters[i]));
                }
            }

            return Expression.Lambda<Func<T, bool>>(exp, param);
        }

        //Or Conditions
        public static Expression<Func<T, bool>> GetNewExpression<T>(List<GridHelper.Filter> filters)
        {
            // No filters passed in #KickIT
            if (filters.Count == 0)
                return null;

            // Create the parameter for the ObjectType (typically the 'x' in your expression (x => 'x')
            // The "parm" string is used strictly for debugging purposes
            ParameterExpression param = Expression.Parameter(typeof(T), "parm");

            // Store the result of a calculated Expression
            Expression exp = null;

            if (filters.Count > 0)
            {
                for (int i = 0; i < filters.Count; i++)
                {
                    if (exp == null)
                        exp = GetExpression<T>(param, filters[i]);
                    else
                        exp = Expression.OrElse(exp, GetExpression<T>(param, filters[i]));
                }
            }

            return Expression.Lambda<Func<T, bool>>(exp, param);
        }

        private static Expression GetExpression<T>(ParameterExpression param, GridHelper.Filter filter)
        {
            if (filter.PropertyName == "AllFields")
            {
                return GetExpressionForAllFields<T>(param, filter);
            }

            // The member you want to evaluate (x => x.FirstName)
            MemberExpression member = Expression.Property(param, filter.PropertyName);

            // The value you want to evaluate
            ConstantExpression constant;// = Expression.Constant(Convert.ToDateTime(filter.Value));

            if (member.Type.Name == "DateTime")
            {
                constant = Expression.Constant(Convert.ToDateTime(filter.Value).Date);
            }
            else if (member.Type.Name == "Int32")
            {
                constant = Expression.Constant(Convert.ToInt32(filter.Value));

            }
            else if (member.Type.Name == "Decimal")
            {
                constant = Expression.Constant(Convert.ToDecimal(filter.Value));

            }
            else if (member.Type.Name == "Boolean")
            {
                constant = Expression.Constant(Convert.ToBoolean(filter.Value));

            }
            else
            {
                constant = Expression.Constant(filter.Value);
            }
            // Determine how we want to apply the expression
            switch (filter.QueryOperator)
            {
                case GridHelper.Operator.Equals:
                    {
                        if (member.Type.Name == "Nullable`1")
                        {
                            var filters = Expression.Constant(
                            Convert.ChangeType(filter.Value, member.Type.GetGenericArguments()[0]));
                            Expression typeFilter = Expression.Convert(filters, member.Type);
                            return Expression.Equal(member, typeFilter);

                        }
                        else
                        {

                            return Expression.Equal(member, constant);
                        }
                    }

                case GridHelper.Operator.Contains:
                    return Expression.Call(member, containsMethod, constant);

                case GridHelper.Operator.GreaterThan:
                    return Expression.GreaterThan(member, constant);

                case GridHelper.Operator.GreaterThanOrEqual:
                    return Expression.GreaterThanOrEqual(member, constant);

                case GridHelper.Operator.LessThan:
                    return Expression.LessThan(member, constant);

                case GridHelper.Operator.LessThanOrEqualTo:
                    return Expression.LessThanOrEqual(member, constant);

                case GridHelper.Operator.StartsWith:
                    return Expression.Call(member, startsWithMethod, constant);

                case GridHelper.Operator.EndsWith:
                    return Expression.Call(member, endsWithMethod, constant);
            }

            return null;
        }

        private static BinaryExpression GetExpression<T>(ParameterExpression param, GridHelper.Filter filter1, GridHelper.Filter filter2)
        {
            Expression result1 = GetExpression<T>(param, filter1);
            Expression result2 = GetExpression<T>(param, filter2);
            return Expression.AndAlso(result1, result2);
        }

        private static Expression GetExpressionForAllFields<T>(ParameterExpression param, GridHelper.Filter filter)
        {
            // Get all properties of the entity
            var properties = typeof(T).GetProperties()
                .Where(p => p.PropertyType == typeof(string) ||
                            p.PropertyType == typeof(int) ||
                            Nullable.GetUnderlyingType(p.PropertyType) == typeof(int));

            Expression combinedExpression = null;

            foreach (var property in properties)
            {
                // Build individual expressions for each property
                var member = Expression.Property(param, property);

                Expression expression = null;

                if (property.PropertyType == typeof(string))
                {
                    // Handle string property with 'Contains'
                    var constant = Expression.Constant(filter.Value.ToString());
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    expression = Expression.Call(member, containsMethod, constant);
                }
                else if (property.PropertyType == typeof(int) || Nullable.GetUnderlyingType(property.PropertyType) == typeof(int))
                {
                    // Handle int and nullable int properties
                    if (int.TryParse(filter.Value, out var intValue))
                    {
                        var constant = Expression.Constant(intValue, typeof(int));

                        // Check for nullable and unwrap the value
                        if (Nullable.GetUnderlyingType(property.PropertyType) != null)
                        {
                            var hasValue = Expression.Property(member, "HasValue");
                            var value = Expression.Property(member, "Value");
                            var equalityCheck = Expression.Equal(value, constant);
                            expression = Expression.AndAlso(hasValue, equalityCheck);
                        }
                        else
                        {
                            // Non-nullable int
                            expression = Expression.Equal(member, constant);
                        }
                    }
                }

                if (expression != null)
                {
                    // Combine with OR
                    combinedExpression = combinedExpression == null
                        ? expression
                        : Expression.OrElse(combinedExpression, expression);
                }
            }

            return combinedExpression;
        }

    }
}
