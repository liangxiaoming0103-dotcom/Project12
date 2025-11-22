using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace COMP3920_G3_Project10
{
    public class PageList<T> : List<T> {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }

        /* 参数：
        items：数据集合
        count：数据量
        pageSize：分页大小
        pageIndex：分页索引 
        */
        public PageList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;

        public bool HasNextPage => PageIndex < TotalPages;
        
        //生成指定分页的数据集
        public static async Task<PageList<T>> CreateAsync(
            IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize)
                .Take(pageSize).ToListAsync();
                
            return new PageList<T>(items, count, pageIndex, pageSize);
        }    
    }
}