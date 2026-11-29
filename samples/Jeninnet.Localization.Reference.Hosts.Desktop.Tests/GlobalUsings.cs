//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

global using System.ComponentModel.DataAnnotations;
global using System.Globalization;
global using System.IO;
global using Jeninnet.Assertions;
global using Jeninnet.Localization.Abstractions;
global using Jeninnet.Localization.Abstractions.Store;
global using Jeninnet.Localization.Integrations.Blazor;
global using Jeninnet.Localization.Providers.Database.SQLite;
global using Jeninnet.Localization.Providers.Memory;
global using Jeninnet.Localization.Providers.ResX;
global using Jeninnet.Localization.Reference.BlazorHybrid;
global using Jeninnet.Localization.Reference.Shared.Application;
global using Jeninnet.Localization.Reference.Shared.Domain;
global using Jeninnet.Localization.Reference.Shared.Localization;
global using Jeninnet.Localization.Reference.WinForms;
global using Jeninnet.Localization.Reference.Wpf;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Localization;
global using Microsoft.VisualStudio.TestTools.UnitTesting;
