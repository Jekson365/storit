import { Box, Stack } from '@mui/material'
import { useEffect } from 'react'
import Upload from '../../../public/upload.svg'
import { saveAs } from 'file-saver'

function CurrentImage({data}) {
  return (
    <>
        <Stack
            zIndex={"100"}
            sx={{
              position:"absolute",
              top:"50%",
              left:"50%",
              transform:"translate(-50%,-50%)",
              display:"flex",
              justifyContent:"center",
              alignItems:'center'
            }}
        >
          <img
                        src={`${import.meta.env.VITE_API}/uploads/${
                          data.folderId
                        }/${data.path}`}
                        style={{
                          width: "250%",
                          height: "250%",
                          objectFit: "cover",
                          display: "block",
                        }}
                      /> 
        <Stack direction={'row'} gap={'20px'} mt={2}>
          <CustomButton data={data.resolution}/>
          <CustomButton data={(data.size / (1024 * 1024)).toFixed(2) + " MB"}/>
          <div className="control"
          onClick={()=>downloadImage(`${import.meta.env.VITE_API}/uploads/${
                          data.folderId
                        }/${data.path}`)}
          style={{background:"white",borderRadius:"50%",width:"50px",height:"50px"}}>
            <img src={Upload}
            style={{
              width:"100%",
              transform:"rotate(180deg)",
              height:"100%",
              objectFit:"cover"
            }}
            />
          </div>
        </Stack>
        </Stack> 
    </>
  )
}

const CustomButton = ({data}) => {
  return (
    <>
      <div className='current-image-control'>{data}</div>
    </>
  )
}

export default CurrentImage
