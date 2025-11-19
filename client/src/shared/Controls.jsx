import React, { useEffect } from 'react'
import Add from '../../public/add.svg'
import Upload from '../../public/upload.svg'
import '../styles/shared.scss'
import { Box, Stack } from '@mui/material'
import { useAuth } from '../pages/hooks/auth/AuthProvider'
import { useLogOut } from '../pages/hooks/auth/useLogOut'
import { PrimaryColor } from '../Config'

function Controls({setOpen}) {
  const {user} = useAuth();
  const {logout} = useLogOut();

  useEffect(()=> {
    console.log(user)
  },[user])
  return (
    <>
    <div className="controls" style={{width:"100px"}}>
        <Stack direction={'column'} gap={'20px'} alignItems={'center'} position={'relative'}>
            <div className="user-info"> 
              <Stack direction={'column'} alignItems={'flex-start'}>
                <p
                  style={{
                    color: PrimaryColor
                  }}
                >
                  {user?.username}
                </p>
                <div className="limit">
                  <div className="filled"
                    style={{
                      width:`${user && (user?.space).toFixed() / user?.maxSpace * 100}%`
                    }}
                  ></div>
                </div>
                  <div className="used-data">
                    {user && user?.space.toFixed(2)} mb / {user?.maxSpace} mb
                  </div>
                <div className="logout" onClick={logout}>
                  გასვლა
                </div>
              </Stack>
            </div>
            <div className="control" onClick={()=> setOpen(true)}>  
            <img src={Add}/>
            </div>
            <div className="control" onClick={()=> setOpen(true)}>
            <img src={Upload}/>
            </div>
        </Stack>
    </div>
    </>
  )
}

export default Controls
