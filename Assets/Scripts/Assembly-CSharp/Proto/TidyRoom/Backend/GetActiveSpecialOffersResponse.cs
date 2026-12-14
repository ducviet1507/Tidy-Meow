using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	[DebuggerDisplay("{ToString(),nq}")]
	public sealed class GetActiveSpecialOffersResponse : IMessage<GetActiveSpecialOffersResponse>, IMessage, IEquatable<GetActiveSpecialOffersResponse>, IDeepCloneable<GetActiveSpecialOffersResponse>, IBufferMessage
	{
		private static readonly MessageParser<GetActiveSpecialOffersResponse> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ActiveSpecialOffersFieldNumber = 1;

		private static readonly FieldCodec<SpecialOffer> _repeated_activeSpecialOffers_codec;

		private readonly RepeatedField<SpecialOffer> activeSpecialOffers_;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageParser<GetActiveSpecialOffersResponse> Parser => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public static MessageDescriptor Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		MessageDescriptor IMessage.Descriptor => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public RepeatedField<SpecialOffer> ActiveSpecialOffers => null;

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public GetActiveSpecialOffersResponse()
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public GetActiveSpecialOffersResponse(GetActiveSpecialOffersResponse other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public GetActiveSpecialOffersResponse Clone()
		{
			return null;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override bool Equals(object other)
		{
			return false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public bool Equals(GetActiveSpecialOffersResponse other)
		{
			return false;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override int GetHashCode()
		{
			return 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public override string ToString()
		{
			return null;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void WriteTo(CodedOutputStream output)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public int CalculateSize()
		{
			return 0;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void MergeFrom(GetActiveSpecialOffersResponse other)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		public void MergeFrom(CodedInputStream input)
		{
		}

		[DebuggerNonUserCode]
		[GeneratedCode("protoc", null)]
		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
		}
	}
}
