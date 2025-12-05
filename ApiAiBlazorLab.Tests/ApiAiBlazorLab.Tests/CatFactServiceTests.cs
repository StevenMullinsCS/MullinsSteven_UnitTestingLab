using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using ApiAiBlazorLab.Services;
using System.Text.Json;

namespace ApiAiBlazorLab.Tests
{
    public class CatFactServiceTests
    {
        string failMessage = "No Cat fact received.";
        [Fact]
        public async Task GetRandomFact_ReturnsFact()
        {
            var json = "{\"fact\":\"Cats sleep 16 hours a day.\",\"length\":32}";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();

            Assert.Equal("Cats sleep 16 hours a day.", result);
        }

        [Fact]
        public async Task MissingFactProperty()
        {
            var json = "{\"length\":32}";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();
            Assert.Equal(failMessage, result);
        }

        [Fact]
        public async Task nullJSON()
        {
            string? json = null;
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();
            Assert.Equal(failMessage, result);
            // I couldnt figure out how to get this to result in the Fallback like in the document. I did get the Exception working for the InvalidJSON however
        }

        [Fact]
        public async Task invalidJSON()
        {
            string json = "Some cats can swim.";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            await Assert.ThrowsAsync<JsonException>(() => service.GetRandomFactAsync());
        }
    }
}
