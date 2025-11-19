import { Stack } from '@mui/material'
import React, { useEffect } from 'react'
import { useAuth } from '../hooks/auth/AuthProvider'
import { useAssignPacket } from '../hooks/packets/useAssignPacket'

function Packets() {
    const {user} = useAuth()
    const {assignPacket,result} = useAssignPacket();
  const packets = [
    {
        id:1,
        name:"უფასო",
        size:100
    },
    {
        id:2,
        name:"კლასიკი",
        size:1000
    },
    {
        id:3,
        name:"პრემიუმი",
        size:15000
    },
  ]

    useEffect(()=> {
        console.log(user)
    },[user])
  const assign = async (e) => {
    await assignPacket(user.id,e.id)
  }
  return (
    <div className='in-center'>
        <Stack direction={'row'} gap={'30px'}>
            {packets.map((e)=> {
                return (
                    <>
                            <div className='packet-box'>
                                <div className='title'>{e.name}</div>
                                <div className='space'>{e.size} MB სივრცე</div>
                                <div className='button'
                                    onClick={() => assign(e)}
                                >შეძენა</div>
                            </div>
                    </>
                )
            })}
        </Stack>
    </div>
  )
}

export default Packets
