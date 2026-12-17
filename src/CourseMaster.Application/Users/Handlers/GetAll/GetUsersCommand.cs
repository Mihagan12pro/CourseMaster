using CourseMaster.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Application.Users.Handlers.GetAll
{
    public record GetUsersCommand(Pagination Pagination) : ICommand;
}
