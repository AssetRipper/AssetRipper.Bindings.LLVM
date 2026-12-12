// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

// Ported from https://github.com/llvm/llvm-project/tree/llvmorg-20.1.2/llvm/include/llvm-c
// Original source is Copyright (c) the LLVM Project and Contributors. Licensed under the Apache License v2.0 with LLVM Exceptions. See NOTICE.txt in the project root for license information.

using System;

namespace LLVMSharp.Interop;

[Flags]
public enum LLVMJITSymbolGenericFlags
{
    LLVMJITSymbolGenericFlagsNone = 0,
    LLVMJITSymbolGenericFlagsExported = ((int)(1U << 0)),
    LLVMJITSymbolGenericFlagsWeak = ((int)(1U << 1)),
    LLVMJITSymbolGenericFlagsCallable = ((int)(1U << 2)),
    LLVMJITSymbolGenericFlagsMaterializationSideEffectsOnly = ((int)(1U << 3)),
}
