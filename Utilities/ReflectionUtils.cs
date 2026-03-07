using System;
using System.Collections.Generic;
using System.Reflection;

namespace JPFonts.Utilities
{
    public static class ReflectionUtils
    {
        /// <summary> Strongest binding flags </summary>
        public const BindingFlags CStrongestBindingFlag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        /// <summary> Cache of MethodInfo </summary>
        /// <remarks> Also uses to throw exception only once. </remarks>
        private static readonly Dictionary<string, MethodInfo> CMethodInfoCache = new Dictionary<string, MethodInfo>();

        // ---------------------------------------------------------------------
        /// <summary>
        /// Get name to ident cached info.
        /// </summary>
        /// <param name="type"> The type containing target member </param>
        /// <param name="name"> Target name </param>
        /// <returns> The name to ident cached info </returns>
        // ---------------------------------------------------------------------
        private static string GetRegisterName(Type type, string name)
        {
            return $"{type.Namespace}.{name}";
        }

        // ---------------------------------------------------------------------
        /// <inheritdoc cref="FindMethod(Type, string, BindingFlags, Type[], ParameterModifier[])"/>
        /// <typeparam name="T"> The type containing target member </typeparam>
        // ---------------------------------------------------------------------
        public static MethodInfo FindMethod<T>(string name, BindingFlags bindingFlags = CStrongestBindingFlag, Type[] argTypes = null, ParameterModifier[] refOutIdent = null)
        {
            return FindMethod(typeof(T), name, bindingFlags, argTypes, refOutIdent);
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Find method from specified type.
        /// </summary>
        /// <param name="type"> The type containing target member </param>
        /// <param name="name"> Target member name </param>
        /// <param name="bindingFlags"> BindingFlags to search target member </param>
        /// <param name="argTypes"> Identifier of types of parameters </param>
        /// <param name="refOutIdent"> Argument modifiers identifier </param>
        /// <returns> MethodInfo of target member. </returns>
        /// <remarks> Return null if target member can not be found. </remarks>
        /// <exception cref="TargetException"> Thrown when member can not be found. </exception>
        // ---------------------------------------------------------------------
        public static MethodInfo FindMethod(Type type, string name, BindingFlags bindingFlags = CStrongestBindingFlag, Type[] argTypes = null, ParameterModifier[] refOutIdent = null)
        {
            var registerName = GetRegisterName(type, name);
            if (CMethodInfoCache.TryGetValue(registerName, out var method))
            {
                return method;
            }

            MethodInfo methodInfo;
            if (argTypes == null)
            {
                methodInfo = type.GetMethod(name, bindingFlags);
            }
            else
            {
                methodInfo = type.GetMethod(name, bindingFlags, Type.DefaultBinder, argTypes, refOutIdent);
            }

            CMethodInfoCache.Add(registerName, methodInfo);

            // Asserts if method is not found.
            if (methodInfo == null)
            {
                // Considering the case its used before loading has done, not use localized text.
                throw new TargetException($"The specified method \"{registerName}\" could not be found.\n" +
                    $"Please report to developper of Kanamoji Fonts.");
            }

            return methodInfo;
        }
    }
}
