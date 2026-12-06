using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using MissingPersons.BLL.DTOs;

namespace MissingPersons.BLL.Validators
{
    public class SendMessageDtosValidator : AbstractValidator<SendMessageDtos>
    {
        public SendMessageDtosValidator()
        {
            RuleFor(x => x.ConversationId).GreaterThan(0)
                .WithMessage("Conversation is required.");

            RuleFor(x => x.SenderId).GreaterThan(0)
                .WithMessage("Sender is required.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Write a message first.")
                .MaximumLength(2000);
        }
    }
}
