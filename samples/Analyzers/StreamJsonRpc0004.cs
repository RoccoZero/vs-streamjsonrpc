namespace StreamJsonRpc0004.Violation
{
#pragma warning disable StreamJsonRpc0004
    partial class Wrapper
    {
        #region Violation
        internal class MyService
        {
        }

        static IJsonRpcMessageFormatter CreateFormatter() => new NerdbankMessagePackFormatter()
        {
            TypeShapeProvider = Witness.GeneratedTypeShapeProvider,
        };

        [GenerateShapeFor<int>]
        private partial class Witness;

        void Foo(Stream s)
        {
            MyService proxy = JsonRpc.Attach<MyService>(new LengthHeaderMessageHandler(s, s, CreateFormatter())); // StreamJsonRpc0004 diagnostic here
            using (proxy as IDisposable)
            {
            }
        }
        #endregion
    }
#pragma warning restore StreamJsonRpc0004
}

namespace StreamJsonRpc0004.Fix
{
    partial class Wrapper
    {
        #region Fix
        [JsonRpcContract, GenerateShape(IncludeMethods = MethodShapeFlags.PublicInstance)]
        internal partial interface IMyService
        {
        }

        static IJsonRpcMessageFormatter CreateFormatter() => new NerdbankMessagePackFormatter()
        {
            TypeShapeProvider = Witness.GeneratedTypeShapeProvider,
        };

        [GenerateShapeFor<int>]
        private partial class Witness;

        void Foo(Stream s)
        {
            IMyService proxy = JsonRpc.Attach<IMyService>(new LengthHeaderMessageHandler(s, s, CreateFormatter()));
            using (proxy as IDisposable)
            {
            }
        }
        #endregion
    }
}
