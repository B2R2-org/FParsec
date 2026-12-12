// Copyright (c) Stephan Tolksdorf 2010
// License: Simplified BSD License. See accompanying documentation.

using System;
using System.Collections;
using System.Collections.Generic;

using Microsoft.FSharp.Core;

namespace FParsec {

internal static class FastGenericEqualityERComparer<T> {
    // if T is a reference type, accessing the field requires a hash table lookup
    public static readonly EqualityComparer<T> Instance = FastGenericEqualityERComparer.Create<T>();

    /// <summary>For reference types it's faster to call Instance.Equals directly
    /// (due to limitations of the inliner of the .NET JIT.)</summary>
    public static bool Equals(T left, T right) {
        return Instance.Equals(left, right);
    }
}

internal static class FastGenericEqualityERComparer {
    public static EqualityComparer<T> Create<T>() {
        if (typeof(T).IsArray || typeof(IStructuralEquatable).IsAssignableFrom(typeof(T)))
            return new StructuralEqualityERComparer<T>();
        return EqualityComparer<T>.Default;
    }

    /// <summary>Forwards all work to F#'s GenericEqualityERComparer.</summary>
    private class StructuralEqualityERComparer<T> : EqualityComparer<T> {
        public override bool Equals(T x, T y) {
            return (object)x == (object)y || LanguagePrimitives.GenericEqualityERComparer.Equals(x, y);
        }

        public override int GetHashCode(T obj) {
            if ((object)obj == null) throw new ArgumentNullException("obj");
            return LanguagePrimitives.GenericEqualityERComparer.GetHashCode(obj);
        }
    }
}

}