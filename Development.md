# Development

## Generating bindings

> All commands use command prompt, not powershell.

Install [ClangSharpPInvokeGenerator](https://github.com/dotnet/clangsharp/).

```text
dotnet tool install --global ClangSharpPInvokeGenerator
```

Generate primary LLVM bindings.

```text
ClangSharpPInvokeGenerator @GenerateLLVM.rsp
```

Generate target initializers separately because their declarations come from
LLVM's included configuration files.

```text
ClangSharpPInvokeGenerator @GenerateLLVMTargets.rsp
```

Generate bindings for custom native code additions.

```text
ClangSharpPInvokeGenerator @GenerateLLVMSharp.rsp
```

## Generating exports files

For Windows targets, the LLVM downloader also extracts `bin\LLVM-C.dll`. It can
be used as input to the exports generator to update the files in `Native`.
