using S7.NetCore.Internal;

namespace S7.NetCore;

/// <summary>
/// 结构体原始字节数据转换。
/// </summary>
public static class S7StructConvert
{
    /// <summary>
    /// 把结构体原始字节数据解码为结构体实例。字段按声明顺序连续映射，布局规则与 <c>ReadStructAsync&lt;T&gt;</c> 一致。
    /// </summary>
    /// <typeparam name="T">结构体类型；支持 bool、byte、short、ushort、int、uint、float、double 与带容量标注的 string 字段。</typeparam>
    /// <param name="rawData">结构体原始字节数据，长度不得小于结构体总占用长度。</param>
    /// <returns>解码后的结构体。</returns>
    /// <exception cref="S7ClientException">
    /// 布局非法（132/136/139）、数据长度不足或字段解码失败（404/406/407/408/409）。
    /// </exception>
    public static T Decode<T>(ReadOnlySpan<byte> rawData)
        where T : struct
    {
        StructLayoutSnapshot snapshot = StructLayoutResolver.Resolve<T>();
        return StructDecoder.Decode<T>(rawData, snapshot);
    }

    /// <summary>
    /// 把结构体原始字节数据解码为结构体实例。字段按声明顺序连续映射，布局规则与 <c>ReadStructAsync&lt;T&gt;</c> 一致。
    /// </summary>
    /// <typeparam name="T">结构体类型；支持 bool、byte、short、ushort、int、uint、float、double 与带容量标注的 string 字段。</typeparam>
    /// <param name="rawData">结构体原始字节数据，长度不得小于结构体总占用长度。</param>
    /// <returns>解码后的结构体。</returns>
    /// <exception cref="S7ClientException">
    /// 布局非法（132/136/139）、数据长度不足或字段解码失败（404/406/407/408/409）。
    /// </exception>
    public static T ToStruct<T>(this ReadOnlyMemory<byte> rawData)
        where T : struct
    {
        return Decode<T>(rawData.Span);
    }

    /// <summary>
    /// 把结构体实例编码为原始字节数据。字段按声明顺序连续映射，布局规则与 <c>WriteStructAsync&lt;T&gt;</c> 一致。
    /// </summary>
    /// <typeparam name="T">结构体类型；支持 bool、byte、short、ushort、int、uint、float、double 与带容量标注的 string 字段。</typeparam>
    /// <param name="value">待编码的结构体值。</param>
    /// <returns>结构体原始字节数据，长度等于结构体总占用长度。</returns>
    /// <exception cref="S7ClientException">布局非法（132/136/139）或字段值非法（134/135/136/138）。</exception>
    public static byte[] Encode<T>(T value)
        where T : struct
    {
        StructLayoutSnapshot snapshot = StructLayoutResolver.Resolve<T>();
        return StructEncoder.Encode(value, snapshot);
    }

    /// <summary>
    /// 把结构体实例编码为原始字节数据。字段按声明顺序连续映射，布局规则与 <c>WriteStructAsync&lt;T&gt;</c> 一致。
    /// </summary>
    /// <typeparam name="T">结构体类型；支持 bool、byte、short、ushort、int、uint、float、double 与带容量标注的 string 字段。</typeparam>
    /// <param name="value">待编码的结构体值。</param>
    /// <returns>结构体原始字节数据，长度等于结构体总占用长度。</returns>
    /// <exception cref="S7ClientException">布局非法（132/136/139）或字段值非法（134/135/136/138）。</exception>
    public static byte[] ToRawData<T>(this T value)
        where T : struct
    {
        return Encode<T>(value);
    }
}
