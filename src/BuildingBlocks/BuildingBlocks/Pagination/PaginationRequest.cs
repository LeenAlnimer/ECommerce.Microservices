namespace BuildingBlocks.Pagination;
public record PaginationRequest(int PageIndex = 0, int PageSize = 10);
/*
 for  example page index 1  will contiain  10 products spo the  data will be 1-10
  page  index  2  with 10 products will contain the products  datat  11-20
   page  index 3  with 10 products witll contain data 21-30
 
 */