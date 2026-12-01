namespace S7.NetCore;

/// <summary>
/// 类型化读取结果。
/// </summary>
/// <param name="Value">解码后的值。</param>
/// <param name="BytesOccupied">该类型占用的字节数；Bool 的字节载体口径为 1。</param>
/// <param name="Address">解析后的地址。</param>
public readonly record struct S7TypedReadResult(S7Value Value, int BytesOccupied, S7Address Address)
{
    private readonly ReadOnlyMemory<byte> _rawData;

    /// <summary>
    /// 使用解码值、占用字节数、解析地址与原始返回字节数据创建结果。
    /// </summary>
    /// <param name="value">解码后的值。</param>
    /// <param name="bytesOccupied">该类型占用的字节数。</param>
    /// <param name="address">解析后的地址。</param>
    /// <param name="rawData">PLC 返回的原始字节数据。</param>
    public S7TypedReadResult(
        S7Value value,
        int bytesOccupied,
        S7Address address,
        ReadOnlyMemory<byte> rawData)
        : this(value, bytesOccupied, address)
    {
        _rawData = rawData;
    }

    /// <summary>本次读取从 PLC 返回的原始字节数据。</summary>
    public ReadOnlySpan<byte> RawData => _rawData.Span;

    /// <summary>本次读取显式使用的数据类型（生效类型）。</summary>
    public S7DataType DataType { get; init; }

    /// <summary>本次读取使用的有效字符串容量；非字符串类型为 0。</summary>
    public int EffectiveCapacity { get; init; }
}
