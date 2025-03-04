using System;
using MeisterSoft.Vector.Domain.Entities.Base;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class DocumentRelation : Entity, IEntityRelation
    {
        public Guid DocumentId { get; private set; }
        public Document Document { get; private set; }

        public Guid? ProjectId { get; private set; }
        public Project Project { get; private set; }

        public Guid? StageId { get; private set; }
        public Stage Stage { get; private set; }

        public Guid? IncomeId { get; private set; }
        public StageIncome Income { get; private set; }

        public Guid? ExpenseId { get; private set; }
        public StageExpense Expense { get; private set; }
                
        private DocumentRelation()
        {

        }

        public DocumentRelation(Stage stage, Guid documentId)
        {
            Stage = stage;
            StageId = stage.Id;

            DocumentId = documentId;
        }

        public DocumentRelation(StageIncome income, Guid documentId)
        {
            Income = income;
            IncomeId = income.Id;

            DocumentId = documentId;
        }

        public DocumentRelation(StageExpense expense, Guid documentId)
        {
            Expense = expense;
            ExpenseId = expense.Id;

            DocumentId = documentId;
        }

        public DocumentRelation(Project project, Guid documentId)
        {
            Project = project;
            ProjectId = project.Id;

            DocumentId = documentId;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public void Recovery()
        {
            IsDeleted = false;
        }
    }
}
