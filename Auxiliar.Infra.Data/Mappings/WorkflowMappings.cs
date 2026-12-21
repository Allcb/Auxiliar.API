using Auxiliar.Domain.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auxiliar.Infra.Data.Mappings
{
    // Textos longos (prompts, entradas e conteúdo gerado pela LLM) precisam de nvarchar(max);
    // sem isso o ApplyGlobalStandards define varchar(100) para toda string.

    public class AgentMapping : IEntityTypeConfiguration<Agent>
    {
        public void Configure(EntityTypeBuilder<Agent> builder)
        {
            builder.Property(agent => agent.Name).HasMaxLength(150).IsRequired();
            builder.Property(agent => agent.Role).HasMaxLength(150);
            builder.Property(agent => agent.SystemPrompt).HasColumnType("nvarchar(max)").IsRequired();
        }
    }

    public class ExecutionMapping : IEntityTypeConfiguration<Execution>
    {
        public void Configure(EntityTypeBuilder<Execution> builder)
        {
            builder.Property(execution => execution.InputCommand).HasColumnType("nvarchar(max)").IsRequired();
            builder.Property(execution => execution.ErrorMessage).HasColumnType("nvarchar(max)");
        }
    }

    public class StepMapping : IEntityTypeConfiguration<Step>
    {
        public void Configure(EntityTypeBuilder<Step> builder)
        {
            builder.HasOne(step => step.Execution)
                   .WithMany(execution => execution.Steps)
                   .HasForeignKey(step => step.ExecutionId);

            builder.HasOne(step => step.Agent)
                   .WithMany(agent => agent.Steps)
                   .HasForeignKey(step => step.AgentId);

            builder.HasOne(step => step.Artifact)
                   .WithMany()
                   .HasForeignKey(step => step.ArtifactId);
        }
    }

    public class ArtifactMapping : IEntityTypeConfiguration<Artifact>
    {
        public void Configure(EntityTypeBuilder<Artifact> builder)
        {
            builder.Property(artifact => artifact.Content).HasColumnType("nvarchar(max)");
            builder.Property(artifact => artifact.FileName).HasMaxLength(255);

            builder.HasOne(artifact => artifact.Execution)
                   .WithMany(execution => execution.Artifacts)
                   .HasForeignKey(artifact => artifact.ExecutionId);

            builder.HasOne(artifact => artifact.Agent)
                   .WithMany(agent => agent.Artifacts)
                   .HasForeignKey(artifact => artifact.AgentId);
        }
    }
}
