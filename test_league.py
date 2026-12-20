import league, tempfile, os
with tempfile.TemporaryDirectory() as folder:
    db=os.path.join(folder,'test.db')
    for user,score,expected in [('A',80,'1 of 1'),('B',70,'2 of 2'),('C',80,'1 of 3'),('B',90,'1 of 3')]:
        result=league.submit('alias=City-'+user*12+'&score='+str(score),db)
        assert result.startswith('Rank '+expected+' ')
    for invalid in ['alias=City-AAAAAAAAAAAA&score=101','alias=wrong&score=50','alias=City-AAAAAAAAAAAA&score=-1','alias=City-AAAAAAAAAAAA&score=1&score=3']:
        try:
            league.submit(invalid,db)
            raise AssertionError('accepted invalid input')
        except ValueError:
            pass
    print('8 league checks passed')
