using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NSubstitute;
using Microsoft.Extensions.Configuration;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure;
using Library.Infrastructure.Data;
using Xunit;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;
    
public class GetLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;

    public GetLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();

        // configure JsonData to point to the repository JSON files in the workspace
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "JsonPaths:Authors", Path.Combine("src", "Library.Console", "Json", "Authors.json") },
            { "JsonPaths:Books", Path.Combine("src", "Library.Console", "Json", "Books.json") },
            { "JsonPaths:BookItems", Path.Combine("src", "Library.Console", "Json", "BookItems.json") },
            { "JsonPaths:Patrons", Path.Combine("src", "Library.Console", "Json", "Patrons.json") },
            { "JsonPaths:Loans", Path.Combine("src", "Library.Console", "Json", "Loans.json") }
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _jsonData = new JsonData(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan when id exists in JSON")]
    public async Task GetLoan_ReturnsLoan_WhenIdExists()
    {
        // Arrange
        var loanId = 11; // exists in src/Library.Console/Json/Loans.json
        var expectedLoan = new Loan { Id = loanId };

        // arrange expected loan on the mock (per request)
        _mockLoanRepository.GetLoan(loanId).Returns(expectedLoan);

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.NotNull(actualLoan);
        Assert.Equal(expectedLoan.Id, actualLoan!.Id);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when loan ID is not found")]
    public async Task GetLoan_ReturnsNullWhenLoanIdIsNotFound()
    {
        // Arrange
        var loanId = 999; // Use a loan ID that does not exist in the Loans.json file
        var expectedLoan = new Loan { Id = loanId, BookItemId = 101, PatronId = 202, LoanDate = DateTime.Now, DueDate = DateTime.Now.AddDays(14) };
        _mockLoanRepository.GetLoan(loanId).Returns(expectedLoan);

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.Null(actualLoan);
    }


}