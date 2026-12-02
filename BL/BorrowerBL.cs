using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Models;
using AutoMapper;
using DAL;
using DTO;

namespace BL
{
    public class BorrowerBL
    {
        private readonly BorrowerDAL _dal;
        private readonly IMapper _mapper;

        public BorrowerBL(BorrowerDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public List<BorrowerDto> GetAll()
        {
            List<Borrower> borrowers = _dal.GetAll();

            return _mapper.Map<List<BorrowerDto>>(borrowers);
        }

        public BorrowerDto? GetById(int id)
        {
            Borrower? borrower = _dal.GetById(id);

            if (borrower == null)
            {
                return null;
            }

            return _mapper.Map<BorrowerDto>(borrower);
        }

        public string Add(CreateBorrowerDto input)
        {

            Borrower borrower = _mapper.Map<Borrower>(input);

            _dal.Add(borrower);

            return "השואל נוסף בהצלחה!";
        }

        public string Update(int id, CreateBorrowerDto input)
        {
            Borrower borrower = _dal.GetById(id);

            _mapper.Map(input, borrower);

            _dal.SaveChanges();

            return "השואל עודכן בהצלחה!";
        }

        public string Delete(int id)
        {
            Borrower? borrower = _dal.GetById(id);

            if (borrower == null)
            {
                return "השואל לא נמצא";
            }

            if (_dal.HasLoans(id))
            {
                return "לא ניתן למחוק שואל שיש לו השאלות";
            }

            _dal.Delete(borrower);

            return "השואל נמחק בהצלחה!";
        }
    }
}

