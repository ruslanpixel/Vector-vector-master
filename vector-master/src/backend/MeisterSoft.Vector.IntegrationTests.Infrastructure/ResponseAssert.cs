using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.IO;
using System.Net;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class ResponseAssert
    {
        public static void Ok(this Response response)
        {
            Assert.Equal(HttpStatusCode.OK, response.Code);
        }

        public static void Created(this Response response)
        {
            Assert.Equal(HttpStatusCode.Created, response.Code);
        }

        public static void NoContent(this Response response)
        {
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        public static void BadRequest(this Response response, string message = null)
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);

            if (message != null)
                Assert.Contains(message, response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        public static void NotFound(this Response response, string message = null)
        {
            Assert.Equal(HttpStatusCode.NotFound, response.Code);

            if (message != null)
                Assert.Contains(message, response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        public static void EntityNotFound<TEntity>(this Response response, Guid entityId) where TEntity : Entity
        {
            Assert.Equal(HttpStatusCode.NotFound, response.Code);

            var expectedMessage = string.Format(EntityNotFoundException<TEntity>.entityNotFoundPattern,
                typeof(TEntity).Name, entityId.ToString());

            Assert.Contains(expectedMessage, response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        public static void ImageNotFound<TEntity>(this Response response, Guid entityId) where TEntity : Entity
        {
            Assert.Equal(HttpStatusCode.NotFound, response.Code);

            var expectedMessage = string.Format(ImageNotSetException<TEntity>.pattern,
                typeof(TEntity).Name, entityId.ToString());

            Assert.Contains(expectedMessage, response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        public static void IsSuccessfulCode(this Response response)
        {
            Assert.True((int)response.Code >= 200 && (int)response.Code <= 299);
        }

        public static void Forbidden(this Response response, string message = null)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.Code);

            if (message != null)
                Assert.Contains(message, response.Content, StringComparison.InvariantCultureIgnoreCase);
        }

        public static void IsSuccessfulCodeAndStreamEqualTo(this FileResponse response, Stream stream)
        {
            response.IsSuccessfulCode();
            response.Stream.Seek(0, SeekOrigin.Begin);
            stream.Seek(0, SeekOrigin.Begin);
            var expectedHashCode = Mdb5Helper.CalculateMd5CheckSum(stream);
            var actualHashCode = Mdb5Helper.CalculateMd5CheckSum(response.Stream);
            Assert.Equal(expectedHashCode, actualHashCode);
        }
    }
}
