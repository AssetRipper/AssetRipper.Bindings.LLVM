// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

// Ported from https://github.com/llvm/llvm-project/tree/llvmorg-20.1.2/llvm/include/llvm-c
// Original source is Copyright (c) the LLVM Project and Contributors. Licensed under the Apache License v2.0 with LLVM Exceptions. See NOTICE.txt in the project root for license information.

using System;
using System.Runtime.InteropServices;

namespace LLVMSharp.Interop;

public static unsafe partial class LLVM
{
    public static string DIFileGetDirectory(LLVMMetadataRef file)
    {
        uint length = 0;
        sbyte* directory = DIFileGetDirectory(file, &length);
        if (directory == null)
        {
            return "";
        }
        return new ReadOnlySpan<byte>(directory, (int)length).AsString();
    }

    public static string DIFileGetFilename(LLVMMetadataRef file)
    {
        uint length = 0;
        sbyte* filename = DIFileGetFilename(file, &length);
        if (filename == null)
        {
            return "";
        }
        return new ReadOnlySpan<byte>(filename, (int)length).AsString();
    }

    public static string DITypeGetName(LLVMMetadataRef type)
    {
        nuint length = 0;
        sbyte* name = DITypeGetName(type, &length);
        if (name == null)
        {
            return "";
        }
        return new ReadOnlySpan<byte>(name, (int)length).AsString();
    }

    [return: NativeTypeName("LLVMBool")]
    public static int InitializeNativeTarget()
    {
        switch (RuntimeInformation.ProcessArchitecture)
        {
            case Architecture.X86:
            case Architecture.X64:
            {
                InitializeX86TargetInfo();
                InitializeX86Target();
                InitializeX86TargetMC();
                return 0;
            }

            case Architecture.Arm:
            case Architecture.Armv6:
            {
                InitializeARMTargetInfo();
                InitializeARMTarget();
                InitializeARMTargetMC();
                return 0;
            }

            case Architecture.Arm64:
            {
                InitializeAArch64TargetInfo();
                InitializeAArch64Target();
                InitializeAArch64TargetMC();
                return 0;
            }

            case Architecture.Wasm:
            {
                InitializeWebAssemblyTargetInfo();
                InitializeWebAssemblyTarget();
                InitializeWebAssemblyTargetMC();
                return 0;
            }

            default:
            {
                return 1;
            }
        }
    }

    [return: NativeTypeName("LLVMBool")]
    public static int InitializeNativeAsmParser()
    {
        switch (RuntimeInformation.ProcessArchitecture)
        {
            case Architecture.X86:
            case Architecture.X64:
            {
                InitializeX86AsmParser();
                return 0;
            }

            case Architecture.Arm:
            case Architecture.Armv6:
            {
                InitializeARMAsmParser();
                return 0;
            }

            case Architecture.Arm64:
            {
                InitializeAArch64AsmParser();
                return 0;
            }

            case Architecture.Wasm:
            {
                InitializeWebAssemblyAsmParser();
                return 0;
            }

            default:
            {
                return 1;
            }
        }
    }

    [return: NativeTypeName("LLVMBool")]
    public static int InitializeNativeAsmPrinter()
    {
        switch (RuntimeInformation.ProcessArchitecture)
        {
            case Architecture.X86:
            case Architecture.X64:
            {
                InitializeX86AsmPrinter();
                return 0;
            }

            case Architecture.Arm:
            case Architecture.Armv6:
            {
                InitializeARMAsmPrinter();
                return 0;
            }

            case Architecture.Arm64:
            {
                InitializeAArch64AsmPrinter();
                return 0;
            }

            case Architecture.Wasm:
            {
                InitializeWebAssemblyAsmPrinter();
                return 0;
            }

            default:
            {
                return 1;
            }
        }
    }

    [return: NativeTypeName("LLVMBool")]
    public static int InitializeNativeDisassembler()
    {
        switch (RuntimeInformation.ProcessArchitecture)
        {
            case Architecture.X86:
            case Architecture.X64:
            {
                InitializeX86Disassembler();
                return 0;
            }

            case Architecture.Arm:
            case Architecture.Armv6:
            {
                InitializeARMDisassembler();
                return 0;
            }

            case Architecture.Arm64:
            {
                InitializeAArch64Disassembler();
                return 0;
            }

            case Architecture.Wasm:
            {
                InitializeWebAssemblyDisassembler();
                return 0;
            }

            default:
            {
                return 1;
            }
        }
    }
}
