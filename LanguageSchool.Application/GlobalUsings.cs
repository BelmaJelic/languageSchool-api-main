// ================================================
// Global using directives — shared across all feature modules
// ================================================

global using MediatR;
global using FluentValidation;
global using LanguageSchool.Application.Abstractions;
global using LanguageSchool.Application.Common;
global using Microsoft.EntityFrameworkCore;
global using System.Text.Json.Serialization;
global using LanguageSchool.Application.Common.Exceptions;
global using LanguageSchool.Domain.Entities.Identity;
global using Microsoft.AspNetCore.Identity;

// Service abstractions
global using IFileStorageService = LanguageSchool.Application.Abstractions.IFileStorageService;
global using IPdfService = LanguageSchool.Application.Abstractions.IPdfService;
global using EnrollmentCertificateData = LanguageSchool.Application.Abstractions.EnrollmentCertificateData;