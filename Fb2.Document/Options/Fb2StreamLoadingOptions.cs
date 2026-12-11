namespace Fb2.Document.LoadingOptions;

/// <summary>
/// Specifies a set of options to use with <see cref="Fb2Document.Load(System.IO.Stream, Fb2StreamLoadingOptions?)"/> and <see cref="Fb2Document.LoadAsync(System.IO.Stream, Fb2StreamLoadingOptions?)"/>.
/// </summary>
/// <param name="LoadUnsafeElements">Indicates if elements with <see cref="Models.Base.Fb2Node.IsUnsafe"/> flag should be loaded. Optional, <see langword="true"/> by default.</param>
/// <param name="LoadNamespaceMetadata">Indicates if <see cref="Models.Base.Fb2Node.NodeMetadata"/> should be loaded. Optional, <see langword="true"/> by default.</param>
/// <param name="CloseInputStream">Indicates if input <see cref="System.IO.Stream"/> should be closed after loading <see cref="Fb2Document"/>. Optional, <see langword="false"/> by default.</param>
public record Fb2StreamLoadingOptions(
    bool LoadUnsafeElements = true,
    bool LoadNamespaceMetadata = true,
    bool CloseInputStream = false) : Fb2LoadingOptions(LoadUnsafeElements, LoadNamespaceMetadata);