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
