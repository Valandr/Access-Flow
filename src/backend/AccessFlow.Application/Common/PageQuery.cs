using AccessFlow.Domain.Exceptions;

namespace AccessFlow.Application.Common;

public sealed class PageQuery
{
    public PageQuery(int page = 1, int pageSize = 10)
    {
        if (page < 1)
        {
            throw new DomainRuleViolationException("Page must be greater than zero.");
        }

        if (pageSize < 1)
        {
            throw new DomainRuleViolationException("PageSize must be greater than zero.");
        }

        if (pageSize > 100)
        {
            throw new DomainRuleViolationException("PageSize cannot exceed 100.");
        }

        Page = page;
        PageSize = pageSize;
    }

    public int Page { get; }

    public int PageSize { get; }
}
