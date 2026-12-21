using Auxiliar.Application.Interfaces;
using Auxiliar.Application.Services;
using Auxiliar.Domain.Core.Bus;
using Auxiliar.Domain.Core.Events;
using Auxiliar.Domain.Core.Notifications;
using Auxiliar.Domain.Interfaces.UoW;
using Auxiliar.Domain.Interfaces.Workflow;
using Auxiliar.Infra.CrossCutting.Bus;
using Auxiliar.Infra.CrossCutting.Bus.EventBus;
using Auxiliar.Infra.CrossCutting.Chain.Extensions;
using Auxiliar.Infra.CrossCutting.Chain.Providers.HttpHandlers;
using Auxiliar.Infra.CrossCutting.LLM.Services;
using Auxiliar.Infra.Data.Context;
using Auxiliar.Infra.Data.EventSourcing;
using Auxiliar.Infra.Data.Repositories;
using Auxiliar.Infra.Data.UoW;
using MediatR;
using Auxiliar.Workflow.Engine;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auxiliar.Infra.CrossCutting.IoC
{
    public class NativeInjectorBootStrapper
    {
        #region Metodos Publicos

        public static void RegisterServices(IServiceCollection services)
        {
            #region Contexts

            services.AddDbContext<AuxiliarContext>();
            services.AddDbContext<EventStoreSQLContext>();

            #endregion Contexts

            #region Chain

            services.ConfigureChain<HttpResponseHandle>(new StatusOk())
                    .Next(new StatusAccepted())
                    .Next(new StatusCreated())
                    .Next(new StatusNoContent())
                    .Next(new StatusNotFound())
                    .Next(new StatusForbidden())
                    .Next(new StatusBadRequest())
                    .Next(new StatusUnauthorized())
                    .Next(new StatusInternalServerError())
                    .Next(new StatusConflict())
                    .Next(new DefaultStatus());

            #endregion Chain

            #region Singleton

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IEventBus, InMemoryEventBus>();

            #endregion Singleton

            #region HttpClients

            services.AddHttpClient(GitHubCopilotService.HttpClientName, (serviceProvider, httpClient) =>
            {
                string _baseUrl = serviceProvider.GetRequiredService<IConfiguration>()["GitHub:BaseUrl"];

                if (!string.IsNullOrWhiteSpace(_baseUrl))
                    httpClient.BaseAddress = new Uri(_baseUrl.EndsWith('/') ? _baseUrl : $"{_baseUrl}/");
            });

            #endregion HttpClients

            #region Scoped

            #region AppServices

            services.AddScoped<IUteisAppService, UteisAppService>();

            #endregion AppServices

            #region Domain - Bus (Mediator)

            services.AddScoped<IMediatorHandler, InMemoryBus>();

            #endregion Domain - Bus (Mediator)

            #region Domain - Notifications

            services.AddScoped<INotificationHandler<DomainNotification>, DomainNotificationHandler>();

            #endregion Domain - Notifications

            #region Infra - Data EventSourcing

            services.AddScoped<IEventStore, SqlEventStore>();
            // services.AddScoped<IEventStoreRepository, EventStoreSQLRepository>();

            #endregion Infra - Data EventSourcing

            #region Infra - Data uow

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            #endregion Infra - Data uow

            #region Infra - Data Workflow

            services.AddScoped<IAgentRepository, AgentRepository>();
            services.AddScoped<IExecutionRepository, ExecutionRepository>();
            services.AddScoped<IArtifactRepository, ArtifactRepository>();
            services.AddScoped<IStepRepository, StepRepository>();
            services.AddScoped<IExecutionContext, WorkflowExecutionContext>();

            #endregion Infra - Data Workflow

            #region Workflow

            services.AddScoped<ILLMService, GitHubCopilotService>();
            services.AddScoped<IWorkflowEngine, WorkflowEngine>();

            #endregion Workflow

            #endregion Scoped
        }

        #endregion Metodos Publicos
    }
}